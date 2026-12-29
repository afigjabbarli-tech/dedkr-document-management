using DEDKR.DocumentManagement.WebAPI.DTOs.DocumentType;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IDocumentTypeRepository
    {
        Task<List<MainDocumentTypeOptionDTO>> GetMainDocumentTypeOptionsAsync(
            string? search,
            CancellationToken cancellationToken = default);

        Task<List<SubDocumentTypeOptionDTO>> GetSubDocumentTypeOptionsAsync(
            long parentDocumentTypeId,
            string? search,
            CancellationToken cancellationToken = default);

        Task<DocumentDateRule?> GetDocumentDateRuleAsync(
            long documentTypeId,
            CancellationToken cancellationToken = default);

        // Seçilmiş sənəd növünə uyğun sənəd nömrəsi qaydasını qaytarır.
        Task<DocumentNumberRule?> GetDocumentNumberRuleAsync(
            long documentTypeId,
            CancellationToken cancellationToken = default);

        // Seçilmiş sənəd növünə uyğun əmlak növlərini qaytarır.
        Task<List<PropertyType>> GetPropertyTypeOptionsAsync(
            long documentTypeId,
            string? search,
            CancellationToken cancellationToken = default);

        Task<List<MainDocumentTypeOptionDTO>>
            GetMainDocumentTypesWithPropertyTypesAsync(
            string? search = null,
            CancellationToken cancellationToken = default);

        Task<DocumentType?> GetChildDocumentTypeByIdAsync(
            long documentTypeId,
            CancellationToken cancellationToken = default);
    }
}