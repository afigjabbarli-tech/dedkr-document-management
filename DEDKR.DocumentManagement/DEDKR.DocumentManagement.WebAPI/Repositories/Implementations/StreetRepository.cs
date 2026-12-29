using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.DTOs.Street;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public sealed class StreetRepository(
        ISqlConnectionFactory connectionFactory)
        : IStreetRepository
    {
        public async Task<List<StreetOptionDTO>> GetStreetOptionsAsync(
            long regionKod,
            string? search = null,
            CancellationToken cancellationToken = default)
        {
            const string procedureName =
                "dbo.USP_GET_STREET_OPTIONS";

            var streets = new List<StreetOptionDTO>();

            await using var connection =
                connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command =
                connection.CreateCommand();

            command.CommandText = procedureName;
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(
                new SqlParameter("@REGION_KOD", SqlDbType.BigInt)
                {
                    Value = regionKod
                });

            command.Parameters.Add(
                new SqlParameter("@SEARCH", SqlDbType.NVarChar, 500)
                {
                    Value = (object?)search ?? DBNull.Value
                });

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            int streetIdOrdinal =
                reader.GetOrdinal("STREET_ID");

            int streetNameOrdinal =
                reader.GetOrdinal("STREET_NAME");

            while (await reader.ReadAsync(cancellationToken))
            {
                streets.Add(new StreetOptionDTO
                {
                    street_id = Convert.ToInt64(
                        reader.GetValue(streetIdOrdinal)),

                    street_name = reader.IsDBNull(streetNameOrdinal)
                        ? null
                        : reader.GetString(streetNameOrdinal)
                });
            }

            return streets;
        }
    }
}
