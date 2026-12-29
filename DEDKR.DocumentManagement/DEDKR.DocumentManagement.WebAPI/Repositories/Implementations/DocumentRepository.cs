using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations;

public sealed class DocumentRepository(ISqlSession session) : IDocumentRepository
{
    public async Task<long> AddDocumentAsync(Document document, CancellationToken cancellationToken = default)
    {
        await using var cmd = session.Connection.CreateCommand();
        cmd.Transaction = session.Transaction;
        cmd.CommandText = """
            INSERT dbo.TBL_DOCUMENTS (DOCUMENT_TYPE_ID,DOCUMENT_DATE,DOCUMENT_NUMBER)
            VALUES (@type,@date,@number);
            SELECT CAST(SCOPE_IDENTITY() AS bigint);
            """;
        cmd.Parameters.Add("@type", SqlDbType.BigInt).Value = document.DocumentTypeId;
        cmd.Parameters.Add("@date", SqlDbType.Date).Value = (object?)document.DocumentDate ?? DBNull.Value;
        cmd.Parameters.Add("@number", SqlDbType.NVarChar, -1).Value = (object?)document.DocumentNumber ?? DBNull.Value;
        return (long)(await cmd.ExecuteScalarAsync(cancellationToken))!;
    }
}
