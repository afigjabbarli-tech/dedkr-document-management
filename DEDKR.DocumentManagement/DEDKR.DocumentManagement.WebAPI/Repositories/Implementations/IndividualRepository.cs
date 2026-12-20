using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class IndividualRepository : IIndividualRepository
    {
        private readonly ISqlSession _sqlSession;

        public IndividualRepository(ISqlSession sqlSession)
        {
            _sqlSession = sqlSession;
        }

        public async Task<long> AddIndividualAsync(
            Individual individual,
            CancellationToken cancellationToken = default)
        {
            const string query = """
                INSERT INTO dbo.TBL_INDIVIDUALS
                (
                    FIRST_NAME,
                    LAST_NAME,
                    PATRONYMIC,
                    IDENTITY_DOCUMENT_SERIAL_NUMBER,
                    ADDRESS,
                    FIN
                )
                VALUES
                (
                    @FirstName,
                    @LastName,
                    @Patronymic,
                    @IdentityDocumentSerialNumber,
                    @Address,
                    @Fin
                );

                SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
                """;

            await using var command =
                _sqlSession.Connection.CreateCommand();

            command.Transaction = _sqlSession.Transaction;
            command.CommandText = query;

            command.Parameters.Add(
                "@FirstName",
                SqlDbType.NVarChar, -1).Value =
                    individual.FirstName;

            command.Parameters.Add(
                "@LastName",
                SqlDbType.NVarChar, -1).Value =
                    individual.LastName;

            command.Parameters.Add(
                "@Patronymic",
                SqlDbType.NVarChar, -1).Value =
                    (object?)individual.Patronymic ?? DBNull.Value;

            command.Parameters.Add(
                "@IdentityDocumentSerialNumber",
                SqlDbType.NVarChar, -1).Value =
                    (object?)individual.IdentityDocumentSerialNumber
                    ?? DBNull.Value;

            command.Parameters.Add(
                "@Address",
                SqlDbType.NVarChar, -1).Value =
                    (object?)individual.Address ?? DBNull.Value;

            command.Parameters.Add(
                "@Fin",
                SqlDbType.NVarChar, -1).Value =
                    (object?)individual.Fin ?? DBNull.Value;

            var result = await command
                .ExecuteScalarAsync(cancellationToken);

            return result is long id
                ? id
                : throw new InvalidOperationException(
                    "Fiziki şəxsin ID-si alınmadı.");
        }
    }
}
