using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class StorageLocationRepository : IStorageLocationRepository
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        public StorageLocationRepository(
            ISqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
        }

        public async Task<List<StorageLocation>> GetStorageLocationOptionsAsync(
            CancellationToken cancellationToken = default)
        {
            const string query = """
                SELECT
                    STORAGE_LOCATION_ID,
                    NAME
                FROM dbo.DIC_STORAGE_LOCATIONS
                ORDER BY STORAGE_LOCATION_ID;
                """;

            var storageLocations = new List<StorageLocation>();

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.CommandText = query;

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                storageLocations.Add(new StorageLocation
                {
                    Id = reader.GetInt64(0),
                    Name = reader.IsDBNull(1)
                        ? null
                        : reader.GetString(1)
                });
            }

            return storageLocations;
        }
    }
}
