using DEDKR.DocumentManagement.WebAPI.Entities;

namespace DEDKR.DocumentManagement.WebAPI.Repositories.Contracts
{
    public interface IPropertyTypeRepository
    {
        Task<List<PropertyType>> GetPropertyTypeOptionsAsync(
            CancellationToken cancellationToken = default);
    }
}