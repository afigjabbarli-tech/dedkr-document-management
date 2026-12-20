using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class DocumentPersonRepository : IDocumentPersonRepository
    {
        private readonly ISqlSession _sqlSession;

        public DocumentPersonRepository(ISqlSession sqlSession)
        {
            _sqlSession = sqlSession;
        }

        public async Task AddDocumentPersonAsync(
            DocumentPerson documentPerson,
            CancellationToken cancellationToken = default)
        {
            const string query = """
                INSERT INTO dbo.TBL_DOCUMENT_PERSONS
                (
                    DOCUMENT_ID,
                    PERSON_TYPE_ID,
                    INDIVIDUAL_ID,
                    LEGAL_ENTITY_ID
                )
                VALUES
                (
                    @DocumentId,
                    @PersonTypeId,
                    @IndividualId,
                    @LegalEntityId
                );
                """;

            await using var command =
                _sqlSession.Connection.CreateCommand();

            command.Transaction = _sqlSession.Transaction;
            command.CommandText = query;

            command.Parameters.Add(
                "@DocumentId",
                SqlDbType.BigInt).Value =
                    documentPerson.DocumentId;

            command.Parameters.Add(
                "@PersonTypeId",
                SqlDbType.BigInt).Value =
                    documentPerson.PersonTypeId;

            command.Parameters.Add(
                "@IndividualId",
                SqlDbType.BigInt).Value =
                    (object?)documentPerson.IndividualId
                    ?? DBNull.Value;

            command.Parameters.Add(
                "@LegalEntityId",
                SqlDbType.BigInt).Value =
                    (object?)documentPerson.LegalEntityId
                    ?? DBNull.Value;

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
