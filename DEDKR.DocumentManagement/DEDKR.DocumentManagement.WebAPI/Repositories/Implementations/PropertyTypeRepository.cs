using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class PropertyTypeRepository : IPropertyTypeRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public PropertyTypeRepository(
            ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<PropertyType>> GetPropertyTypeOptionsAsync(
            CancellationToken cancellationToken = default)
        {
            const string query = """
                SELECT
                    PROPERTY_TYPE_ID,
                    NAME
                FROM dbo.DIC_PROPERTY_TYPES
                ORDER BY PROPERTY_TYPE_ID;
                """;

            var propertyTypes = new List<PropertyType>();

            await using var connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.CommandText = query;

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                propertyTypes.Add(new PropertyType
                {
                    Id = reader.GetInt64(0),
                    Name = reader.IsDBNull(1)
                        ? null
                        : reader.GetString(1)
                });
            }

            return propertyTypes;
        }
    }
}
