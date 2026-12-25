using DEDKR.DocumentManagement.WebAPI.DTOs.DocumentType;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IDocumentTypeService
    {
        Task<List<DocumentTypeOptionDTO>> GetDocumentTypeOptionsAsync(
            long? parentId = null,
            string? search = null,
            CancellationToken cancellationToken = default);
    }
}
