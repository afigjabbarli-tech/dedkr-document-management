using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using System.Data;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations
{
    public class DocumentTypeFieldRepository
        : IDocumentTypeFieldRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public DocumentTypeFieldRepository(
            ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<DocumentTypeField>>
            GetByDocumentTypeIdAsync(
                long documentTypeId,
                CancellationToken cancellationToken = default)
        {
            const string query = """
                SELECT
                    DTF.DOCUMENT_TYPE_FIELD_ID,
                    DTF.FIELD_DATA_TYPE_ID,
                    DF.CODE,
                    DF.NAME,
                    FDT.NAME AS DATA_TYPE,
                    DTF.UI_CONTROL,
                    DTF.IS_REQUIRED,
                    DTF.DISPLAY_ORDER
                FROM dbo.TBL_DOCUMENT_TYPE_FIELDS AS DTF

                INNER JOIN dbo.DIC_DOCUMENT_FIELDS AS DF
                    ON DF.DOCUMENT_FIELD_ID = DTF.DOCUMENT_FIELD_ID

                INNER JOIN dbo.DIC_FIELD_DATA_TYPES AS FDT
                    ON FDT.FIELD_DATA_TYPE_ID = DTF.FIELD_DATA_TYPE_ID

                WHERE DTF.DOCUMENT_TYPE_ID = @DocumentTypeId

                ORDER BY DTF.DISPLAY_ORDER;
                """;

            var fields = new List<DocumentTypeField>();

            await using var connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();

            command.CommandText = query;

            command.Parameters.Add(
                "@DocumentTypeId",
                SqlDbType.BigInt).Value = documentTypeId;

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                fields.Add(new DocumentTypeField
                {
                    Id = reader.GetInt64(0),
                    FieldDataTypeId = reader.GetInt64(1),
                    Code = reader.GetString(2),
                    Name = reader.GetString(3),
                    DataType = reader.GetString(4),
                    UiControl = reader.GetString(5),
                    IsRequired = reader.GetBoolean(6),
                    DisplayOrder = reader.GetInt32(7)
                });
            }

            return fields;
        }
    }
}
