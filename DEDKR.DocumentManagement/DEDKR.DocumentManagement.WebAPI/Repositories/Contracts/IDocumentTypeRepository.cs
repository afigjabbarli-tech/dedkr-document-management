using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IDocumentTypeRepository
    {
        Task<List<DocumentType>> GetAllDocumentTypesAsync(
            CancellationToken cancellationToken = default);
    }
}