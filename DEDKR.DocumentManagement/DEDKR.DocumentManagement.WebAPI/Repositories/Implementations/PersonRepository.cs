using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public sealed class PersonRepository(
        ISqlSession session) : IPersonRepository
    {
        public async Task<long> AddPersonAsync(
            Person person,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(person);

            const string query = """
                INSERT INTO [dbo].[TBL_PERSONS]
                (
                    PERSON_TYPE_ID
                )
                VALUES
                (
                    @PERSON_TYPE_ID
                );

                SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
                """;

            await using var command =
                session.Connection.CreateCommand();

            command.Transaction = session.Transaction;
            command.CommandText = query;
            command.CommandType = CommandType.Text;

            command.Parameters.Add(
                "@PERSON_TYPE_ID",
                SqlDbType.BigInt).Value = person.PersonTypeId;

            var result = await command.ExecuteScalarAsync(
                cancellationToken);

            if (result is not long personId)
            {
                throw new InvalidOperationException(
                    "Yaradılmış şəxsin identifikatorunu əldə etmək mümkün olmadı.");
            }

            return personId;
        }
    }
}