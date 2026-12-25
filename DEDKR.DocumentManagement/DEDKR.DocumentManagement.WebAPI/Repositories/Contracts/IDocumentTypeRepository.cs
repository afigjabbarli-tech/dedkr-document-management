using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IDocumentTypeRepository
    {
        Task<List<DocumentType>> GetAllDocumentTypesAsync(
            CancellationToken cancellationToken = default);

        Task<bool?> HasChildrenAsync(
            long documentTypeId,
            CancellationToken cancellationToken = default);

        Task<DocumentType?> GetByIdAsync(
            long documentTypeId,
            CancellationToken cancellationToken = default);

        Task<List<DocumentType>> GetOptionsAsync(
            long? parentId = null,
            string? search = null,
            CancellationToken cancellationToken = default);
    }
}