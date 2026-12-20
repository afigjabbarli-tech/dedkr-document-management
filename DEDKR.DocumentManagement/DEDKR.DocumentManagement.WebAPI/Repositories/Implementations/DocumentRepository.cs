using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly ISqlSession _sqlSession;

        public DocumentRepository(ISqlSession sqlSession)
        {
            _sqlSession = sqlSession;
        }

        public async Task<long> AddDocumentAsync(
            Document document,
            CancellationToken cancellationToken = default)
        {
            const string query = """
                INSERT INTO dbo.TBL_DOCUMENTS
                (
                    DOCUMENT_TYPE_ID,
                    DOCUMENT_NAME,
                    ISSUING_AUTHORITY_NAME,
                    DOCUMENT_DATE,
                    DOCUMENT_NUMBER,
                    SIGNATORY_NAME
                )
                VALUES
                (
                    @DocumentTypeId,
                    @DocumentName,
                    @IssuingAuthorityName,
                    @DocumentDate,
                    @DocumentNumber,
                    @SignatoryName
                );

                SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
                """;

            await using var command =
                _sqlSession.Connection.CreateCommand();

            command.Transaction = _sqlSession.Transaction;
            command.CommandText = query;

            command.Parameters.Add(
                "@DocumentTypeId",
                SqlDbType.BigInt).Value = document.DocumentTypeId;

            command.Parameters.Add(
                "@DocumentName",
                SqlDbType.NVarChar, -1).Value = document.DocumentName;

            command.Parameters.Add(
                "@IssuingAuthorityName",
                SqlDbType.NVarChar, -1).Value =
                    (object?)document.IssuingAuthorityName ?? DBNull.Value;

            command.Parameters.Add(
                "@DocumentDate",
                SqlDbType.Date).Value = document.DocumentDate;

            command.Parameters.Add(
                "@DocumentNumber",
                SqlDbType.NVarChar, -1).Value = document.DocumentNumber;

            command.Parameters.Add(
                "@SignatoryName",
                SqlDbType.NVarChar, -1).Value =
                    (object?)document.SignatoryName ?? DBNull.Value;

            var result = await command
                .ExecuteScalarAsync(cancellationToken);

            return (long)result!;
        }
    }
}