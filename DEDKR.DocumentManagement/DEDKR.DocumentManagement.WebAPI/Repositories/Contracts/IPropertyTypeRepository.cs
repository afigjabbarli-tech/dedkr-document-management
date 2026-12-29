using DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType;
using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IPropertyTypeRepository
    {
        Task<List<PropertyType>> GetPropertyTypeOptionsAsync(
            string? search,
            CancellationToken cancellationToken = default);

        // Seçilmiş əmlak növünə uyğun texniki xana qaydalarını qaytarır.
        Task<List<PropertyTypeFieldRule>> GetPropertyTypeFieldRulesAsync(
            long propertyTypeId,
            CancellationToken cancellationToken = default);

        Task<List<PropertyTypeWithDocumentTypeCountDTO>>
            GetPropertyTypesWithDocumentTypeCountsAsync(
                CancellationToken cancellationToken = default);
    }
}