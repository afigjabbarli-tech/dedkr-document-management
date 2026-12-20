using DEDKR.DocumentManagement.WebAPI.Common.UnitOfWork.Contracts;
using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using Microsoft.Data.SqlClient;

namespace DEDKR.DocumentManagement.WebAPI.Common.UnitOfWork.Implementations
{
    public class UnitOfWork : IUnitOfWork, ISqlSession
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        private SqlConnection? _connection;
        private SqlTransaction? _transaction;
        private bool _disposed;

        public UnitOfWork(
            ISqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
        }

        public SqlConnection Connection =>
            _connection ?? throw new InvalidOperationException(
                "SQL connection yaradılmayıb.");

        public SqlTransaction Transaction =>
            _transaction ?? throw new InvalidOperationException(
                "Transaction başladılmayıb.");

        public async Task BeginTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_transaction is not null)
            {
                throw new InvalidOperationException(
                    "Aktiv transaction artıq mövcuddur.");
            }

            try
            {
                _connection = _sqlConnectionFactory.CreateConnection();

                await _connection.OpenAsync(cancellationToken);

                _transaction = (SqlTransaction)await _connection
                    .BeginTransactionAsync(cancellationToken);
            }
            catch
            {
                await ReleaseResourcesAsync();
                throw;
            }
        }

        public async Task CommitAsync(
            CancellationToken cancellationToken = default)
        {
            if (_transaction is null)
            {
                throw new InvalidOperationException(
                    "Aktiv transaction mövcud deyil.");
            }

            await _transaction.CommitAsync(cancellationToken);

            await ReleaseResourcesAsync();
        }

        public async Task RollbackAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (_transaction?.Connection is not null)
                {
                    await _transaction.RollbackAsync(cancellationToken);
                }
            }
            finally
            {
                await ReleaseResourcesAsync();
            }
        }

        private async Task ReleaseResourcesAsync()
        {
            try
            {
                if (_transaction is not null)
                {
                    await _transaction.DisposeAsync();
                }
            }
            finally
            {
                _transaction = null;

                if (_connection is not null)
                {
                    await _connection.DisposeAsync();
                    _connection = null;
                }
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;

            await ReleaseResourcesAsync();
        }
    }
}
