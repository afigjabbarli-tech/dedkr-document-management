using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public sealed class DocumentTypePropertyTypeRepository(
        ISqlSession session) : IDocumentTypePropertyTypeRepository
    {
        public async Task<bool>
            IsPropertyTypeAllowedForDocumentTypeAsync(
                long documentTypeId,
                long propertyTypeId,
                CancellationToken cancellationToken = default)
        {
            const string query = """
                SELECT CAST(
                    CASE
                        WHEN EXISTS
                        (
                            SELECT 1
                            FROM [dbo].[TBL_DOCUMENT_TYPE_PROPERTY_TYPES]
                            WHERE DOCUMENT_TYPE_ID = @DOCUMENT_TYPE_ID
                              AND PROPERTY_TYPE_ID = @PROPERTY_TYPE_ID
                        )
                        THEN 1
                        ELSE 0
                    END AS BIT
                );
                """;

            await using var command =
                session.Connection.CreateCommand();

            command.Transaction = session.Transaction;
            command.CommandText = query;
            command.CommandType = CommandType.Text;

            command.Parameters.Add(
                "@DOCUMENT_TYPE_ID",
                SqlDbType.BigInt).Value = documentTypeId;

            command.Parameters.Add(
                "@PROPERTY_TYPE_ID",
                SqlDbType.BigInt).Value = propertyTypeId;

            var result = await command.ExecuteScalarAsync(
                cancellationToken);

            return result is bool isAllowed && isAllowed;
        }
    }
}