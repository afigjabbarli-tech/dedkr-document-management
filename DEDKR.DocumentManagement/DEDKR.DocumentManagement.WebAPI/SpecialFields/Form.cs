using System.Text.Json.Serialization;
using System.Globalization;
using System.Text.Json;

namespace DEDKR.DocumentManagement.WebAPI.SpecialFields;

public sealed record Choice(string value, string label);
public sealed record Condition(string field, string equals);
public sealed record Field(string code, string label, string control, bool required,
    int? row = null, Field[]? children = null, Choice[]? options = null, Condition? when = null);
public sealed record Form(long document_type_id, int version, Field[] fields,
    bool date_required, bool number_required, string? number_label, int? exact_length)
{
    public string? ValidateHeader(DateOnly? date, string? number)
    {
        if (date_required && date is null)
            throw new FormError(422, "document_date", "Sənədin tarixi mütləqdir.");
        number = string.IsNullOrWhiteSpace(number) ? null : number.Trim();
        string label = number_label ?? "Sənədin nömrəsi";
        if (number_required && number is null)
            throw new FormError(422, "document_number", $"{label} mütləqdir.");
        if (number != null && exact_length is int n && number.Length != n)
            throw new FormError(422, "document_number", $"{label} {n} simvoldan ibarət olmalıdır.");
        return number;
    }
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record Edit(int version, [property: JsonRequired] int revision, JsonElement fields);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record NewDocument(long document_type_id, int version, JsonElement fields,
    DateOnly? document_date = null, string? document_number = null);
public sealed record Scalar(string path, string item, string kind, string value);
public sealed class FormError(int status, string key, string message) : Exception(message)
{
    public int Status { get; } = status;
    public string Key { get; } = key;
}

public static class FieldValidator
{
    const int MaxItems = 500;
    static FormError Error(string path, string message) => new(422, path, message);

    public static List<Scalar> Validate(Field[] schema, JsonElement values)
    {
        List<Scalar> index = [];
        int remaining = 5000;
        Visit(schema, values, "", "fields", 0);
        return index;

        void Visit(Field[] fields, JsonElement obj, string prefix, string location, int depth)
        {
            if (depth > 12 || obj.ValueKind != JsonValueKind.Object)
                throw Error(location, "Obyekt gözlənilir.");
            var definitions = fields.ToDictionary(x => x.code, StringComparer.Ordinal);
            Dictionary<string, JsonElement> supplied = new(StringComparer.Ordinal);
            foreach (var property in obj.EnumerateObject())
            {
                if (!definitions.ContainsKey(property.Name) || !supplied.TryAdd(property.Name, property.Value))
                    throw Error(location + "." + property.Name, "Naməlum və ya təkrarlanan sahə.");
            }
            foreach (var field in fields)
            {
                string path = prefix + field.code;
                string item = location + "." + field.code;
                bool present = supplied.TryGetValue(field.code, out var v);
                if (field.when is { } rule && (!supplied.TryGetValue(rule.field, out var parent)
                    || parent.ValueKind != JsonValueKind.String || parent.GetString() != rule.equals))
                {
                    if (present) throw Error(item, "Bu seçim üçün sahə aktiv deyil.");
                    continue;
                }
                if (!present)
                {
                    if (field.required) throw Error(item, "Məcburi sahədir.");
                    continue;
                }
                if (--remaining < 0 || path.Length > 320 || item.Length > 390)
                    throw Error(item, "Forma limitini keçmisiniz.");
                int start = index.Count;
                switch (field.control)
                {
                    case "group":
                        Visit(field.children!, v, path + ".", item, depth + 1);
                        break;
                    case "repeater":
                    case "list":
                    case "multi-select":
                        if (v.ValueKind != JsonValueKind.Array || v.GetArrayLength() is < 1 or > MaxItems)
                            throw Error(item, $"1–{MaxItems} element gözlənilir.");
                        HashSet<string> seen = new(StringComparer.Ordinal);
                        int i = 0;
                        foreach (var child in v.EnumerateArray())
                        {
                            string at = $"{item}[{i++}]";
                            if (--remaining < 0) throw Error(at, "Element sayı həddən çoxdur.");
                            if (field.control == "repeater")
                            {
                                Visit(field.children!, child, path + ".", at, depth + 1);
                                continue;
                            }
                            var text = Text(child, at);
                            if (field.control == "multi-select" &&
                                (!seen.Add(text) || !field.options!.Any(o => o.value == text)))
                                throw Error(at, "Yanlış və ya təkrarlanan seçim.");
                            index.Add(new(path, at, "text", text));
                        }
                        break;
                    default:
                        index.Add(Parse(field, v, path, item));
                        break;
                }
                if (index.Count == start) throw Error(item, "Boş qrup göndərilə bilməz.");
            }
            if (depth > 0 && supplied.Count == 0) throw Error(location, "Boş obyekt.");
        }
    }

    static string Text(JsonElement v, string item)
    {
        if (v.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(v.GetString()) ||
            v.GetString()!.Length > 8000 || v.GetString()!.Contains('\0'))
            throw Error(item, "1–8000 simvoldan ibarət mətn gözlənilir.");
        return v.GetString()!;
    }

    static Scalar Parse(Field f, JsonElement v, string path, string item)
    {
        var culture = CultureInfo.InvariantCulture;
        switch (f.control)
        {
            case "text":
            case "select":
                string s = Text(v, item);
                if (f.control == "select" && !f.options!.Any(o => o.value == s))
                    throw Error(item, "Seçim siyahıda yoxdur.");
                return new(path, item, "text", s);
            case "integer" when v.ValueKind == JsonValueKind.Number && v.TryGetInt64(out var l):
                return new(path, item, "num", l.ToString(culture));
            case "decimal":
            case "percent":
                if (v.ValueKind != JsonValueKind.Number) break;
                string raw = v.GetRawText();
                int dot = raw.IndexOf('.');
                if (raw.IndexOfAny(['e', 'E']) >= 0 || (dot >= 0 && raw.Length - dot > 9)
                    || !v.TryGetDecimal(out var n) || n <= -1e20m || n >= 1e20m
                    || (f.control == "percent" && n is < 0 or > 100)) break;
                return new(path, item, "num", n.ToString(culture));
            case "boolean" when v.ValueKind is JsonValueKind.True or JsonValueKind.False:
                return new(path, item, "bit", v.GetBoolean() ? "1" : "0");
            case "date" when DateOnly.TryParseExact(Text(v, item), "yyyy-MM-dd", culture, DateTimeStyles.None, out _):
                return new(path, item, "date", v.GetString()!);
            case "time" when TimeOnly.TryParseExact(Text(v, item), ["HH:mm", "HH:mm:ss"], culture, DateTimeStyles.None, out var time):
                return new(path, item, "time", time.ToString("HH:mm:ss", culture));
        }
        throw Error(item, $"Dəyərin formatı yanlışdır ({f.control}).");
    }
}

public sealed record DocumentHeader(long document_id, long document_type_id,
    string? document_number, DateOnly? document_date);
public sealed record DocumentDetails(DocumentHeader header, int version, int revision,
    DateTime? created_utc, Field[] schema, JsonElement fields);
