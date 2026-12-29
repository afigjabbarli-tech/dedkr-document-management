using DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IPropertyTypeService
    {
        Task<List<PropertyTypeOptionDTO>> GetPropertyTypeOptionsAsync(
            string? search,
            CancellationToken cancellationToken = default);

        // Seçilmiş əmlak növünə uyğun texniki xana qaydalarını qaytarır.
        Task<List<PropertyTypeFieldRuleDTO>> GetPropertyTypeFieldRulesAsync(
            long propertyTypeId,
            CancellationToken cancellationToken = default);

        Task<List<PropertyTypeWithDocumentTypeCountDTO>>
            GetPropertyTypesWithDocumentTypeCountsAsync(
                CancellationToken cancellationToken = default);
    }
}
