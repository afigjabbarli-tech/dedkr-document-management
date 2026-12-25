using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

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

        public async Task<bool?> HasChildrenAsync(
            long documentTypeId,
            CancellationToken cancellationToken = default)
        {
            const string query = """
                SELECT CAST(
                    CASE WHEN EXISTS
                    (
                        SELECT 1
                        FROM dbo.DIC_DOCUMENT_TYPES AS C
                        WHERE C.PARENT_DOCUMENT_TYPE_ID = D.DOCUMENT_TYPE_ID
                    )
                    THEN 1 ELSE 0 END
                AS BIT)
                FROM dbo.DIC_DOCUMENT_TYPES AS D
                WHERE D.DOCUMENT_TYPE_ID = @DocumentTypeId;
                """;

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.CommandText = query;

            command.Parameters.Add(
                "@DocumentTypeId",
                SqlDbType.BigInt).Value = documentTypeId;

            var result = await command.ExecuteScalarAsync(cancellationToken);

            return result is bool hasChildren
                ? hasChildren
                : null;
        }

        public async Task<DocumentType?> GetByIdAsync(
            long documentTypeId,
            CancellationToken cancellationToken = default)
                {
                    const string query = """
                SELECT
                    DOCUMENT_TYPE_ID,
                    PARENT_DOCUMENT_TYPE_ID,
                    NAME
                FROM dbo.DIC_DOCUMENT_TYPES
                WHERE DOCUMENT_TYPE_ID = @DocumentTypeId;
                """;

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.CommandText = query;

            command.Parameters.Add(
                "@DocumentTypeId",
                SqlDbType.BigInt).Value = documentTypeId;

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return new DocumentType
            {
                Id = reader.GetInt64(0),

                ParentId = reader.IsDBNull(1)
                    ? null
                    : reader.GetInt64(1),

                Name = reader.IsDBNull(2)
                    ? null
                    : reader.GetString(2)
            };
        }

        public async Task<List<DocumentType>> GetOptionsAsync(
            long? parentId = null,
            string? search = null,
            CancellationToken cancellationToken = default)
                {
                    const string query = """
                SELECT
                    DOCUMENT_TYPE_ID,
                    PARENT_DOCUMENT_TYPE_ID,
                    NAME
                FROM dbo.DIC_DOCUMENT_TYPES
                WHERE
                (
                    (@ParentId IS NULL AND PARENT_DOCUMENT_TYPE_ID IS NULL)
                    OR
                    (PARENT_DOCUMENT_TYPE_ID = @ParentId)
                )
                AND
                (
                    @Search IS NULL
                    OR NAME LIKE N'%' + @Search + N'%' ESCAPE N'~'
                )
                ORDER BY DOCUMENT_TYPE_ID;
                """;

            var documentTypes = new List<DocumentType>();

            await using var connection =
                _sqlConnectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.CommandText = query;

            search = string.IsNullOrWhiteSpace(search)
                ? null
                : search.Trim();

            if (search is not null)
            {
                search = search
                    .Replace("~", "~~")
                    .Replace("%", "~%")
                    .Replace("_", "~_")
                    .Replace("[", "~[");
            }

            command.Parameters.Add(
                "@ParentId",
                SqlDbType.BigInt).Value =
                    (object?)parentId ?? DBNull.Value;

            command.Parameters.Add(
                "@Search",
                SqlDbType.NVarChar,
                500).Value =
                    (object?)search ?? DBNull.Value;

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