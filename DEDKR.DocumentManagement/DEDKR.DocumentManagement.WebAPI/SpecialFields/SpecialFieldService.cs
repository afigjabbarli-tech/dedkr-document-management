using DEDKR.DocumentManagement.WebAPI.Common.UnitOfWork.Contracts;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.SpecialFields;

public sealed class SpecialFieldService : ISpecialFieldService
{
    private readonly IUnitOfWork unit;
    private readonly IDocumentRepository documents;
    private readonly IDocumentTypeFieldRepository definitions;
    private readonly ISpecialFieldStore store;

    public SpecialFieldService(IUnitOfWork unit, IDocumentRepository documents,
        IDocumentTypeFieldRepository definitions, ISpecialFieldStore store)
    {
        this.unit = unit;
        this.documents = documents;
        this.definitions = definitions;
        this.store = store;
    }

    async Task<T> Run<T>(Func<Task<T>> action, CancellationToken ct)
    {
        await unit.BeginTransactionAsync(ct);
        try
        {
            T result = await action();
            await unit.CommitAsync(ct);
            return result;
        }
        catch
        {
            await unit.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public Task<Form> GetForm(long type, CancellationToken ct) => Run(() => definitions.GetFormAsync(type, ct), ct);
    public Task<DocumentDetails> Read(long id, int? revision, CancellationToken ct) => Run(() => store.Read(id, revision, ct), ct);

    static FormError Conflict() => new(409, "revision", "Forma və ya sənəd dəyişib. Yenidən oxuyun.");

    public Task<long> Create(NewDocument dto, CancellationToken ct) => Run(async () =>
    {
        var form = await definitions.GetFormAsync(dto.document_type_id, ct);
        if (form.version != dto.version) throw Conflict();
        var index = FieldValidator.Validate(form.fields, dto.fields);
        var id = await documents.AddDocumentAsync(new Document
        {
            DocumentTypeId = dto.document_type_id,
            DocumentNumber = form.ValidateHeader(dto.document_date, dto.document_number),
            DocumentDate = dto.document_date?.ToDateTime(TimeOnly.MinValue)
        }, ct);
        await store.Append(id, form, 1, dto.fields, index, ct);
        return id;
    }, ct);

    // Full replacement. Old snapshots remain readable by revision.
    public Task<int> Replace(long id, Edit dto, CancellationToken ct) => Run(async () =>
    {
        var state = await store.Lock(id, ct);
        if (state.Revision != dto.revision) throw Conflict();
        var form = await definitions.GetFormAsync(state.Type, ct);
        if (form.version != dto.version) throw Conflict();
        var index = FieldValidator.Validate(form.fields, dto.fields);
        int next = checked(dto.revision + 1);
        await store.Append(id, form, next, dto.fields, index, ct);
        return next;
    }, ct);
}
