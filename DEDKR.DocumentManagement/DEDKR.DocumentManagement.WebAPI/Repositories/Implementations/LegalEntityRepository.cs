using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class LegalEntityRepository : ILegalEntityRepository
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;
        private readonly ISqlSession _sqlSession;

        public LegalEntityRepository(
            ISqlConnectionFactory sqlConnectionFactory,
            ISqlSession sqlSession)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
            _sqlSession = sqlSession;
        }

        // VÖEN əsasında hüquqi şəxsin məlumatlarını əldə edir.
        public async Task<LegalEntity?> GetLegalEntityByTinAsync(
            string tin,
            CancellationToken cancellationToken = default)
        {
            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await using var command = new SqlCommand(
                "dbo.USP_GET_LEGAL_ENTITY_BY_TIN",
                connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(
                "@TIN", SqlDbType.NVarChar, -1).Value = tin;

            await connection.OpenAsync(cancellationToken);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            var legalEntity = new LegalEntity
            {
                PersonId = reader.GetInt64(
                    reader.GetOrdinal("PERSON_ID")),

                PersonTypeId = reader.GetInt64(
                    reader.GetOrdinal("PERSON_TYPE_ID")),

                Name = reader["NAME"] as string,

                Tin = reader["TIN"] as string,

                Address = reader["ADDRESS"] as string
            };

            if (await reader.ReadAsync(cancellationToken))
            {
                throw new InvalidOperationException(
                    "Eyni VÖEN-ə uyğun bir neçə hüquqi şəxs tapıldı.");
            }

            return legalEntity;
        }

        // Hüquqi şəxsin məlumatlarını bazaya əlavə edir.
        public async Task<long> AddLegalEntityAsync(
            LegalEntity legalEntity,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(legalEntity);

            const string query = """
                INSERT INTO [dbo].[TBL_LEGAL_ENTITIES]
                (
                    PERSON_ID,
                    PERSON_TYPE_ID,
                    NAME,
                    TIN,
                    ADDRESS
                )
                VALUES
                (
                    @PERSON_ID,
                    @PERSON_TYPE_ID,
                    @NAME,
                    @TIN,
                    @ADDRESS
                );
                """;

            await using var command =
                _sqlSession.Connection.CreateCommand();

            command.Transaction = _sqlSession.Transaction;
            command.CommandText = query;
            command.CommandType = CommandType.Text;

            command.Parameters.Add(
                "@PERSON_ID",
                SqlDbType.BigInt).Value =
                    legalEntity.PersonId;

            command.Parameters.Add(
                "@PERSON_TYPE_ID",
                SqlDbType.BigInt).Value =
                    legalEntity.PersonTypeId;

            command.Parameters.Add(
                "@NAME",
                SqlDbType.NVarChar,
                -1).Value =
                    (object?)legalEntity.Name ?? DBNull.Value;

            command.Parameters.Add(
                "@TIN",
                SqlDbType.NVarChar,
                -1).Value =
                    (object?)legalEntity.Tin ?? DBNull.Value;

            command.Parameters.Add(
                "@ADDRESS",
                SqlDbType.NVarChar,
                -1).Value =
                    (object?)legalEntity.Address ?? DBNull.Value;

            await command.ExecuteNonQueryAsync(
                cancellationToken);

            return legalEntity.PersonId;
        }
    }
}