namespace DEDKR.DocumentManagement.WebAPI.SpecialFields;

public interface ISpecialFieldService
{
    Task<Form> GetForm(long type, CancellationToken ct = default);
    Task<DocumentDetails> Read(long id, int? revision = null, CancellationToken ct = default);
    Task<long> Create(NewDocument dto, CancellationToken ct = default);
    Task<int> Replace(long id, Edit dto, CancellationToken ct = default);
}
