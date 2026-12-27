using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using Microsoft.Data.SqlClient;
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

        // Şəxs növlərini verilənlər bazasından əldə edir.
        public async Task<List<PersonType>> GetPersonTypeOptionsAsync(
            CancellationToken cancellationToken = default)
        {
            var result = new List<PersonType>();

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await using var command = new SqlCommand(
                "dbo.USP_GET_PERSON_TYPE_OPTIONS",
                connection);

            command.CommandType = CommandType.StoredProcedure;

            await connection.OpenAsync(cancellationToken);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            var personTypeIdOrdinal = reader.GetOrdinal("PERSON_TYPE_ID");
            var nameOrdinal = reader.GetOrdinal("NAME");
            var descriptionOrdinal = reader.GetOrdinal("DESCRIPTION");

            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new PersonType
                {
                    PersonTypeId = reader.GetInt64(personTypeIdOrdinal),

                    Name = reader.GetString(nameOrdinal),

                    Description = reader.IsDBNull(descriptionOrdinal)
                        ? null
                        : reader.GetString(descriptionOrdinal)
                });
            }

            return result;
        }
    }
}
