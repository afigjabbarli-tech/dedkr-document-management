using DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts
{
    public interface IPropertyTypeService
    {
        Task<List<PropertyTypeOptionDTO>> GetPropertyTypeOptionsAsync(
            string? search = null,
            CancellationToken cancellationToken = default);
    }
}