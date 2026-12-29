using DEDKR.DocumentManagement.WebAPI.Entities;

using DEDKR.DocumentManagement.WebAPI.SpecialFields;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IDocumentTypeFieldRepository
    {
        // Called inside the service's unit of work.
        Task<Form> GetFormAsync(long documentTypeId, CancellationToken cancellationToken = default);

        Task<List<DocumentTypeField>> GetByDocumentTypeIdAsync(
            long documentTypeId,
            CancellationToken cancellationToken = default);
    }
}
