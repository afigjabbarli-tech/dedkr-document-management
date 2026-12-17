using DEDKR.DocumentManagement.WebAPI.DTOs.DocumentType;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IDocumentTypeService
    {
        Task<List<DocumentTypeOptionDTO>> GetDocumentTypeOptionsAsync(
            CancellationToken cancellationToken);
    }
}
