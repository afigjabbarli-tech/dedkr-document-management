using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class IssuingAuthorityCategoryRepository
        : IIssuingAuthorityCategoryRepository
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        public IssuingAuthorityCategoryRepository(
            ISqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
        }

        public async Task<List<IssuingAuthorityCategory>> GetIssuingAuthorityCategoryOptionsAsync(
            CancellationToken cancellationToken = default)
        {
            const string query = """
                SELECT
                    ISSUING_AUTHORITY_CATEGORY_ID,
                    NAME
                FROM dbo.DIC_ISSUING_AUTHORITY_CATEGORIES
                ORDER BY ISSUING_AUTHORITY_CATEGORY_ID;
                """;

            var categories = new List<IssuingAuthorityCategory>();

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.CommandText = query;

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                categories.Add(new IssuingAuthorityCategory
                {
                    Id = reader.GetInt64(0),
                    Name = reader.IsDBNull(1)
                        ? null
                        : reader.GetString(1)
                });
            }

            return categories;
        }
    }
}
