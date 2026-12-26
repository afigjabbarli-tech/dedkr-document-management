using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IDocumentTypeFieldRepository
    {
        Task<List<DocumentTypeField>> GetByDocumentTypeIdAsync(
            long documentTypeId,
            CancellationToken cancellationToken = default);
    }
}
