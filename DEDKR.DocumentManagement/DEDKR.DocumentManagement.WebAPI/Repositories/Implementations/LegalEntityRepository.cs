using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class LegalEntityRepository : ILegalEntityRepository
    {
        private readonly ISqlSession _sqlSession;

        public LegalEntityRepository(ISqlSession sqlSession)
        {
            _sqlSession = sqlSession;
        }

        public async Task<long> AddLegalEntityAsync(
            LegalEntity legalEntity,
            CancellationToken cancellationToken = default)
        {
            const string query = """
                INSERT INTO dbo.TBL_LEGAL_ENTITIES
                (
                    FULL_NAME,
                    TIN,
                    ADDRESS
                )
                VALUES
                (
                    @FullName,
                    @Tin,
                    @Address
                );

                SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
                """;

            await using var command =
                _sqlSession.Connection.CreateCommand();

            command.Transaction = _sqlSession.Transaction;
            command.CommandText = query;

            command.Parameters.Add(
                "@FullName",
                SqlDbType.NVarChar, -1).Value =
                    (object?)legalEntity.FullName ?? DBNull.Value;

            command.Parameters.Add(
                "@Tin",
                SqlDbType.NVarChar, -1).Value =
                    (object?)legalEntity.Tin ?? DBNull.Value;

            command.Parameters.Add(
                "@Address",
                SqlDbType.NVarChar, -1).Value =
                    (object?)legalEntity.Address ?? DBNull.Value;

            var result = await command
                .ExecuteScalarAsync(cancellationToken);

            return result is long id
                ? id
                : throw new InvalidOperationException(
                    "Hüquqi şəxsin ID-si alınmadı.");
        }
    }
}
