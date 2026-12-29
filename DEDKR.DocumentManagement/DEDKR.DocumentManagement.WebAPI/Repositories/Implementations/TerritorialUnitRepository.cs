using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.DTOs.TerritorialUnit;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public sealed class TerritorialUnitRepository
        : ITerritorialUnitRepository
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;
        public TerritorialUnitRepository(ISqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
        }
        public async Task<List<TerritorialUnitOptionDTO>>
            GetTerritorialUnitOptionsAsync(
                string? search = null,
                CancellationToken cancellationToken = default)
        {
            const string procedureName =
                "dbo.USP_GET_TERRITORIAL_UNIT_OPTIONS";

            var territorialUnits =
                new List<TerritorialUnitOptionDTO>();

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command =
                connection.CreateCommand();

            command.CommandText = procedureName;

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.Add(
                "@SEARCH",
                SqlDbType.NVarChar,
                500
            ).Value = (object?)search ?? DBNull.Value;

            await using var reader =
                await command.ExecuteReaderAsync(
                    cancellationToken);

            int territorialUnitIdOrdinal =
                reader.GetOrdinal("TERRITORIAL_UNIT_ID");

            int fullAddressOrdinal =
                reader.GetOrdinal("FULL_ADDRESS");

            while (await reader.ReadAsync(cancellationToken))
            {
                territorialUnits.Add(
                    new TerritorialUnitOptionDTO
                    {
                        territorial_unit_id =
                            Convert.ToInt64(
                                reader.GetValue(
                                    territorialUnitIdOrdinal)),

                        full_address =
                            reader.IsDBNull(fullAddressOrdinal)
                                ? null
                                : reader.GetString(fullAddressOrdinal)
                    });
            }

            return territorialUnits;
        }
    }
}