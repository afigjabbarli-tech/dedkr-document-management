using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public sealed class DocumentPersonRepository(
        ISqlSession session) : IDocumentPersonRepository
    {
        public async Task AddDocumentPersonAsync(
            DocumentPerson documentPerson,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(documentPerson);

            const string query = """
                INSERT INTO [dbo].[TBL_DOCUMENT_PERSONS]
                (
                    DOCUMENT_ID,
                    PERSON_ID
                )
                VALUES
                (
                    @DOCUMENT_ID,
                    @PERSON_ID
                );
                """;

            await using var command =
                session.Connection.CreateCommand();

            command.Transaction = session.Transaction;
            command.CommandText = query;
            command.CommandType = CommandType.Text;

            command.Parameters.Add(
                "@DOCUMENT_ID",
                SqlDbType.BigInt).Value =
                    documentPerson.DocumentId;

            command.Parameters.Add(
                "@PERSON_ID",
                SqlDbType.BigInt).Value =
                    documentPerson.PersonId;

            await command.ExecuteNonQueryAsync(
                cancellationToken);
        }
    }
}