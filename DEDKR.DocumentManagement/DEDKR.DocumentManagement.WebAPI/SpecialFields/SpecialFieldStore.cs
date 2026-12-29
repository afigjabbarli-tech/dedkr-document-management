using DEDKR.DocumentManagement.WebAPI.Database.Contracts;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace DEDKR.DocumentManagement.WebAPI.SpecialFields;

public sealed class SpecialFieldStore(ISqlSession session) : ISpecialFieldStore
{
    SqlCommand Command(string text, params (string key, long value)[] args)
    {
        var cmd = new SqlCommand(text, session.Connection, session.Transaction);
        foreach (var (key, value) in args) cmd.Parameters.Add(key, SqlDbType.BigInt).Value = value;
        return cmd;
    }

    public async Task<(long Type, int Revision)> Lock(long id, CancellationToken ct)
    {
        using var cmd = Command("""
            SELECT d.DOCUMENT_TYPE_ID,ISNULL(s.REVISION,0)
            FROM dbo.TBL_DOCUMENTS d WITH(UPDLOCK,HOLDLOCK)
            OUTER APPLY (SELECT TOP(1) REVISION FROM dbo.SF_REVISION
                         WHERE DOCUMENT_ID=d.DOCUMENT_ID ORDER BY REVISION DESC) s
            WHERE d.DOCUMENT_ID=@id
            """, ("@id", id));
        await using var r = await cmd.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) throw Missing();
        return (r.GetInt64(0), r.GetInt32(1));
    }

    public async Task Append(long id, Form form, int revision, JsonElement fields, IReadOnlyList<Scalar> index, CancellationToken ct)
    {
        using var cmd = Command("""
            INSERT dbo.SF_REVISION(DOCUMENT_ID,REVISION,TYPE_ID,VERSION_NO,FIELD_VALUES)
            VALUES(@id,@rev,@type,@version,@fields);
            DELETE FROM dbo.SF_SEARCH WHERE DOCUMENT_ID=@id;
            INSERT dbo.SF_SEARCH(DOCUMENT_ID,REVISION,ORDINAL,FIELD_PATH,ITEM_PATH,
                                 TEXT_VALUE,NUM_VALUE,DATE_VALUE,BIT_VALUE,TIME_VALUE)
            SELECT @id,@rev,CONVERT(int,j.[key]),v.p,v.i,
                CASE WHEN v.k='text' THEN v.val END,
                CONVERT(decimal(28,8),CASE WHEN v.k='num' THEN v.val END),
                CONVERT(date,CASE WHEN v.k='date' THEN v.val END,23),
                CONVERT(bit,CASE WHEN v.k='bit' THEN v.val END),
                CONVERT(time(0),CASE WHEN v.k='time' THEN v.val END)
            FROM OPENJSON(@idx) j CROSS APPLY OPENJSON(j.value)
            WITH(p nvarchar(320) '$.path',i nvarchar(400) '$.item',k varchar(10) '$.kind',
                 val nvarchar(max) '$.value') v;
            """, ("@id", id), ("@rev", revision), ("@type", form.document_type_id), ("@version", form.version));
        cmd.Parameters.Add("@fields", SqlDbType.NVarChar, -1).Value = fields.GetRawText();
        cmd.Parameters.Add("@idx", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(index);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    static FormError Missing() => new(404, "document_id", "Sənəd və ya versiya tapılmadı.");

    public async Task<DocumentDetails> Read(long id, int? revision, CancellationToken ct)
    {
        using var cmd = Command("""
            SELECT d.DOCUMENT_TYPE_ID,d.DOCUMENT_NUMBER,d.DOCUMENT_DATE,
                s.VERSION_NO,s.REVISION,s.CREATED_UTC,
                f.FIELDS,s.FIELD_VALUES
            FROM dbo.TBL_DOCUMENTS d
            OUTER APPLY (SELECT TOP(1) * FROM dbo.SF_REVISION r
                WHERE r.DOCUMENT_ID=d.DOCUMENT_ID AND (@rev=-1 OR r.REVISION=@rev)
                ORDER BY r.REVISION DESC) s
            LEFT JOIN dbo.SF_SCHEMA f ON f.TYPE_ID=s.TYPE_ID AND f.VERSION_NO=s.VERSION_NO
            WHERE d.DOCUMENT_ID=@id
            """, ("@id", id), ("@rev", revision ?? -1));
        await using var r = await cmd.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct) || (r.IsDBNull(3) && revision.HasValue)) throw Missing();
        var header = new DocumentHeader(id, r.GetInt64(0),
            r.IsDBNull(1) ? null : r.GetString(1),
            r.IsDBNull(2) ? null : DateOnly.FromDateTime(r.GetDateTime(2)));
        if (r.IsDBNull(3))
            return new(header, 0, 0, null, [], JsonSerializer.SerializeToElement(new { }));
        return new(header, r.GetInt32(3), r.GetInt32(4),
            DateTime.SpecifyKind(r.GetDateTime(5), DateTimeKind.Utc),
            JsonSerializer.Deserialize<Field[]>(r.GetString(6))!,
            JsonSerializer.Deserialize<JsonElement>(r.GetString(7)));
    }
}
