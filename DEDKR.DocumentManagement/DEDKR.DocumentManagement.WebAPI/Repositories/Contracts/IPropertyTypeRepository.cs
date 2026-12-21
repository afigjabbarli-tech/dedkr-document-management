using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IPropertyTypeRepository
    {
        Task<List<PropertyType>> GetPropertyTypeOptionsAsync(
            CancellationToken cancellationToken = default);

        Task<PropertyType?> GetByIdAsync(
            long propertyTypeId,
            CancellationToken cancellationToken = default);

        Task<bool> IsAllowedForDocumentTypeAsync(
            long propertyTypeId,
            long documentTypeId,
            CancellationToken cancellationToken = default);
    }
}