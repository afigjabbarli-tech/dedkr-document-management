using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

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

        public async Task<List<PropertyType>> GetOptionsAsync(
            string? search = null,
            CancellationToken cancellationToken = default)
        {
            const string query = """
                SELECT
                    PROPERTY_TYPE_ID,
                    NAME
                FROM dbo.DIC_PROPERTY_TYPES
                WHERE
                (
                    @Search IS NULL
                    OR NAME LIKE N'%' + @Search + N'%' ESCAPE N'~'
                )
                ORDER BY PROPERTY_TYPE_ID;
                """;

            var propertyTypes = new List<PropertyType>();

            await using var connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.CommandText = query;

            search = string.IsNullOrWhiteSpace(search)
                ? null
                : search.Trim();

            if (search is not null)
            {
                search = search
                    .Replace("~", "~~")
                    .Replace("%", "~%")
                    .Replace("_", "~_")
                    .Replace("[", "~[");
            }

            command.Parameters.Add(
                "@Search",
                SqlDbType.NVarChar,
                500).Value =
                    (object?)search ?? DBNull.Value;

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

        public async Task<PropertyType?> GetByIdAsync(
    long propertyTypeId,
    CancellationToken cancellationToken = default)
        {
            const string query = """
        SELECT
            PROPERTY_TYPE_ID,
            NAME
        FROM dbo.DIC_PROPERTY_TYPES
        WHERE PROPERTY_TYPE_ID = @PropertyTypeId;
        """;

            await using var connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.CommandText = query;

            command.Parameters.Add(
                "@PropertyTypeId",
                SqlDbType.BigInt).Value = propertyTypeId;

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return new PropertyType
            {
                Id = reader.GetInt64(0),
                Name = reader.IsDBNull(1)
                    ? null
                    : reader.GetString(1)
            };
        }

        public async Task<bool> IsAllowedForDocumentTypeAsync(
    long propertyTypeId,
    long documentTypeId,
    CancellationToken cancellationToken = default)
        {
            const string query = """
        SELECT CAST(
            CASE WHEN EXISTS
            (
                SELECT 1
                FROM dbo.TBL_DOCUMENT_TYPE_PROPERTY_TYPES
                WHERE PROPERTY_TYPE_ID = @PropertyTypeId
                  AND DOCUMENT_TYPE_ID = @DocumentTypeId
            )
            THEN 1 ELSE 0 END
        AS BIT);
        """;

            await using var connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.CommandText = query;

            command.Parameters.Add(
                "@PropertyTypeId",
                SqlDbType.BigInt).Value = propertyTypeId;

            command.Parameters.Add(
                "@DocumentTypeId",
                SqlDbType.BigInt).Value = documentTypeId;

            var result = await command
                .ExecuteScalarAsync(cancellationToken);

            return (bool)result!;
        }
    }
}
