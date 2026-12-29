using System.Text.Json;

namespace DEDKR.DocumentManagement.WebAPI.SpecialFields
{
    public interface ISpecialFieldStore
    {
        Task<(long Type, int Revision)> Lock(long id, CancellationToken ct);
        Task Append(long id, Form form, int revision, JsonElement fields,
            IReadOnlyList<Scalar> index, CancellationToken ct);
        Task<DocumentDetails> Read(long id, int? revision, CancellationToken ct);
    }
}
