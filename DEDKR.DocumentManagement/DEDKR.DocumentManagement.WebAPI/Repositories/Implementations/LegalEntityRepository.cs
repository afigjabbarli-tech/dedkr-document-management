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

        public LegalEntityRepository(
            ISqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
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

            command.Parameters.Add("@TIN", SqlDbType.NVarChar, -1)
                .Value = tin;

            await connection.OpenAsync(cancellationToken);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
                return null;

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
    }
}
