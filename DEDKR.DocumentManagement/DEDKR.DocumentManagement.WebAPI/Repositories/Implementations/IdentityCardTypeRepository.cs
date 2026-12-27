using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class IdentityCardTypeRepository : IIdentityCardTypeRepository
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        public IdentityCardTypeRepository(
            ISqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
        }

        // Şəxsiyyət vəsiqəsinin növlərini verilənlər bazasından əldə edir.
        public async Task<List<IdentityCardType>> GetIdentityCardTypeOptionsAsync(
            CancellationToken cancellationToken = default)
        {
            var result = new List<IdentityCardType>();

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await using var command = new SqlCommand(
                "dbo.USP_GET_IDENTITY_CARD_TYPE_OPTIONS",
                connection);

            command.CommandType = CommandType.StoredProcedure;

            await using var connectionScope = connection;
            await connection.OpenAsync(cancellationToken);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            var identityCardTypeIdOrdinal =
                reader.GetOrdinal("IDENTITY_CARD_TYPE_ID");

            var nameOrdinal = reader.GetOrdinal("NAME");

            var descriptionOrdinal = reader.GetOrdinal("DESCRIPTION");

            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new IdentityCardType
                {
                    IdentityCardTypeId =
                        reader.GetInt64(identityCardTypeIdOrdinal),

                    Name = reader.GetString(nameOrdinal),

                    Description = reader.IsDBNull(descriptionOrdinal)
                        ? null
                        : reader.GetString(descriptionOrdinal)
                });
            }

            return result;
        }
    }
}
