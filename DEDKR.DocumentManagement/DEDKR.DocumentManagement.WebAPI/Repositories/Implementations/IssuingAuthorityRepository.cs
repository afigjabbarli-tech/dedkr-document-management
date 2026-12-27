using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class IssuingAuthorityRepository
        : IIssuingAuthorityRepository
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        public IssuingAuthorityRepository(
            ISqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
        }

        public async Task<List<IssuingAuthority>> GetOptionsAsync(
            string? search = null,
            CancellationToken cancellationToken = default)
        {
            const string query = """
                SELECT
                    ISSUING_AUTHORITY_ID,
                    ISSUING_AUTHORITY_CATEGORY_ID,
                    NAME
                FROM dbo.DIC_ISSUING_AUTHORITIES
                WHERE
                (
                    @Search IS NULL
                    OR NAME LIKE N'%' + @Search + N'%' ESCAPE N'~'
                )
                ORDER BY ISSUING_AUTHORITY_ID;
                """;

            var issuingAuthorities = new List<IssuingAuthority>();

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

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
                issuingAuthorities.Add(new IssuingAuthority
                {
                    Id = reader.GetInt64(0),

                    CategoryId = reader.GetInt64(1),

                    Name = reader.IsDBNull(2)
                        ? null
                        : reader.GetString(2)
                });
            }

            return issuingAuthorities;
        }
    }
}