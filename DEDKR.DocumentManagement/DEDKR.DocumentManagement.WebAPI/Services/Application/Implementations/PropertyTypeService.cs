using DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class PropertyTypeService : IPropertyTypeService
    {
        private readonly IPropertyTypeRepository _propertyTypeRepository;
        public PropertyTypeService(IPropertyTypeRepository propertyTypeRepository)
        {
            _propertyTypeRepository = propertyTypeRepository;
        }
        public async Task<List<PropertyTypeOptionDTO>> GetPropertyTypeOptionsAsync(
            string? search = null,
            CancellationToken cancellationToken = default)
        {
            var propertyTypes =
                await _propertyTypeRepository.GetOptionsAsync(
                    search,
                    cancellationToken);

            return propertyTypes.Select(x => new PropertyTypeOptionDTO
            {
                Id = x.Id,
                Name = x.Name
            }).ToList();
        }
    }
}
