using DEDKR.DocumentManagement.WebAPI.DTOs.DocumentType;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IDocumentTypeService
    {
        Task<List<MainDocumentTypeOptionDTO>> GetMainDocumentTypeOptionsAsync(
            string? search,
            CancellationToken cancellationToken = default);

        Task<List<SubDocumentTypeOptionDTO>> GetSubDocumentTypeOptionsAsync(
            long parentDocumentTypeId,
            string? search,
            CancellationToken cancellationToken = default);

        Task<DocumentDateRuleDTO> GetDocumentDateRuleAsync(
            long documentTypeId,
            CancellationToken cancellationToken = default);

        Task<DocumentNumberRuleDTO> GetDocumentNumberRuleAsync(
            long documentTypeId,
            CancellationToken cancellationToken = default);
    }
}
