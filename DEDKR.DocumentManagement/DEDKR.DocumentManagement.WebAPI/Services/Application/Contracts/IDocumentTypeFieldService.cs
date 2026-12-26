using DEDKR.DocumentManagement.WebAPI.DTOs.DocumentTypeField;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IDocumentTypeFieldService
    {
        Task<List<DocumentTypeFieldOptionDTO>> GetByDocumentTypeIdAsync(
            long documentTypeId,
            CancellationToken cancellationToken = default);
    }
}
