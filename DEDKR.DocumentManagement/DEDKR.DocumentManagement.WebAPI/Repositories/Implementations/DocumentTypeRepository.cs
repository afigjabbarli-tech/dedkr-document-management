using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class DocumentTypeRepository : IDocumentTypeRepository
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        public DocumentTypeRepository(
            ISqlConnectionFactory sqlConnectionFactory)
        {
            _sqlConnectionFactory = sqlConnectionFactory;
        }

        public async Task<List<DocumentType>> GetAllDocumentTypesAsync(
            CancellationToken cancellationToken = default)
        {
            const string query = """
                SELECT
                    DOCUMENT_TYPE_ID,
                    PARENT_DOCUMENT_TYPE_ID,
                    NAME
                FROM dbo.DIC_DOCUMENT_TYPES
                ORDER BY DOCUMENT_TYPE_ID;
                """;

            var documentTypes = new List<DocumentType>();

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.CommandText = query;

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                documentTypes.Add(new DocumentType
                {
                    Id = reader.GetInt64(0),

                    ParentId = reader.IsDBNull(1)
                        ? null
                        : reader.GetInt64(1),

                    Name = reader.IsDBNull(2)
                        ? null
                        : reader.GetString(2)
                });
            }

            return documentTypes;
        }
    }
}