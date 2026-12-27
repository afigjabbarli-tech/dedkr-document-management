using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.DTOs.IssuingAuthority;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using Microsoft.Data.SqlClient;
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

        public async Task<List<IssuingAuthorityOptionDTO>> GetIssuingAuthorityOptionsAsync(
            long documentTypeId,
            string? search,
            CancellationToken cancellationToken = default)
        {
            var result = new List<IssuingAuthorityOptionDTO>();

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await using var command = new SqlCommand(
                "dbo.USP_GET_ISSUING_AUTHORITY_OPTIONS",
                connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@DOCUMENT_TYPE_ID", SqlDbType.BigInt)
                .Value = documentTypeId;

            command.Parameters.Add("@SEARCH", SqlDbType.NVarChar, -1)
                .Value = (object?)search ?? DBNull.Value;

            await connection.OpenAsync(cancellationToken);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new IssuingAuthorityOptionDTO
                {
                    value = reader.GetInt64(0),
                    label = reader.GetString(1)
                });
            }

            return result;
        }
    }
}
