using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class PersonTypeRepository : IPersonTypeRepository
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        public PersonTypeRepository(
            ISqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
        }

        public async Task<PersonType?> GetByIdAsync(
            long personTypeId,
            CancellationToken cancellationToken = default)
        {
            const string query = """
                SELECT
                    PERSON_TYPE_ID,
                    NAME
                FROM dbo.DIC_PERSON_TYPES
                WHERE PERSON_TYPE_ID = @PersonTypeId;
                """;

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.CommandText = query;

            command.Parameters.Add(
                "@PersonTypeId",
                SqlDbType.BigInt).Value = personTypeId;

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return new PersonType
            {
                Id = reader.GetInt64(0),
                Name = reader.IsDBNull(1)
                    ? null
                    : reader.GetString(1)
            };
        }
    }
}
