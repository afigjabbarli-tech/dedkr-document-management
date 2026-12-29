using DEDKR.DocumentManagement.WebAPI.DTOs.DocumentType;
using DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType;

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

        // Seçilmiş sənəd növünə uyğun əmlak növlərini seçim siyahısı kimi qaytarır.
        Task<List<PropertyTypeOptionDTO>> GetPropertyTypeOptionsAsync(
            long documentTypeId,
            string? search,
            CancellationToken cancellationToken = default);

        Task<List<MainDocumentTypeOptionDTO>>
        GetMainDocumentTypesWithPropertyTypesAsync(
        string? search = null,
        CancellationToken cancellationToken = default);
    }
}
