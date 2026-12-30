using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.DTOs.IssuingAuthority;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public sealed class IssuingAuthorityRepository
        : IIssuingAuthorityRepository
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        public IssuingAuthorityRepository(
            ISqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
        }

        public async Task<List<IssuingAuthorityOptionDTO>>
            GetIssuingAuthorityOptionsAsync(
                CancellationToken cancellationToken = default)
        {
            const string procedureName =
                "dbo.USP_GET_ISSUING_AUTHORITY_OPTIONS";

            var issuingAuthorities =
                new List<IssuingAuthorityOptionDTO>();

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command =
                connection.CreateCommand();

            command.CommandText = procedureName;
            command.CommandType = CommandType.StoredProcedure;

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                issuingAuthorities.Add(
                    new IssuingAuthorityOptionDTO
                    {
                        value = reader.GetInt64(0),

                        label = reader.IsDBNull(1)
                            ? null
                            : reader.GetString(1)
                    });
            }

            return issuingAuthorities;
        }
    }
}