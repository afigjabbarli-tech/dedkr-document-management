using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.SpecialFields;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Implementations;

// Compatibility projection for the pre-existing flat options service.
// IDs refer to template rows. New clients submit stable field codes.
public sealed class DocumentTypeFieldRepository : IDocumentTypeFieldRepository
{
    private readonly ISqlSession _session;
    private readonly ISqlConnectionFactory _factory;

    public DocumentTypeFieldRepository(ISqlSession session, ISqlConnectionFactory factory)
    {
        _session = session;
        _factory = factory;
    }

    public Task<Form> GetFormAsync(long documentTypeId, CancellationToken cancellationToken = default)
        => LoadAsync(_session.Connection, _session.Transaction, documentTypeId, cancellationToken);

    private static async Task<Form> LoadAsync(SqlConnection connection, SqlTransaction? transaction,
        long type, CancellationToken ct)
    {
        using var cmd = new SqlCommand("""
            SELECT f.VERSION_NO,f.FIELDS,d.IS_REQUIRED,n.IS_REQUIRED,n.NUMBER_LABEL,n.EXACT_LENGTH
            FROM (SELECT TOP(1) VERSION_NO,FIELDS,TYPE_ID FROM dbo.SF_SCHEMA WITH(HOLDLOCK)
                  WHERE TYPE_ID=@type ORDER BY VERSION_NO DESC) f
            LEFT JOIN dbo.TBL_DOCUMENT_DATE_RULES d WITH(HOLDLOCK) ON d.DOCUMENT_TYPE_ID=f.TYPE_ID
            LEFT JOIN dbo.TBL_DOCUMENT_NUMBER_RULES n WITH(HOLDLOCK) ON n.DOCUMENT_TYPE_ID=f.TYPE_ID
            WHERE NOT EXISTS(SELECT 1 FROM dbo.DIC_DOCUMENT_TYPES WHERE PARENT_DOCUMENT_TYPE_ID=@type)
            """, connection, transaction);
        cmd.Parameters.Add("@type", SqlDbType.BigInt).Value = type;
        await using var r = await cmd.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) throw new FormError(404, "document_type_id", "Forma tapılmadı.");
        if (r.IsDBNull(2) || r.IsDBNull(3)) throw new FormError(409, "rules", "Sənəd qaydaları natamamdır.");
        var form = new Form(type, r.GetInt32(0), JsonSerializer.Deserialize<Field[]>(r.GetString(1))!,
            r.GetBoolean(2), r.GetBoolean(3), r.IsDBNull(4) ? null : r.GetString(4), r.IsDBNull(5) ? null : r.GetInt32(5));
        if (await r.ReadAsync(ct)) throw new FormError(409, "rules", "Eyni növ üçün təkrar qayda var.");
        return form;
    }


    public async Task<List<DocumentTypeField>> GetByDocumentTypeIdAsync(
        long documentTypeId, CancellationToken cancellationToken = default)
    {
        await using var connection = _factory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        var form = await LoadAsync(connection, null, documentTypeId, cancellationToken);
        return form.fields.Select((f, i) =>
        {
            var (type, name) = f.control switch
            {
                "integer" => (2, "INTEGER"),
                "decimal" or "percent" => (3, "DECIMAL"),
                "date" => (4, "DATE"),
                "boolean" => (5, "BOOLEAN"),
                "time" => (6, "TIME"),
                "group" => (7, "OBJECT"),
                "list" or "multi-select" or "repeater" => (8, "ARRAY"),
                _ => (1, "TEXT")
            };
            return new DocumentTypeField
            {
                Id = f.row ?? throw new InvalidOperationException("Field template ID missing."),
                Code = f.code,
                Name = f.label,
                UiControl = f.control,
                IsRequired = f.required,
                DisplayOrder = i + 1,
                FieldDataTypeId = type,
                DataType = name
            };
        }).ToList();
    }
}
