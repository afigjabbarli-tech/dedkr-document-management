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
            CancellationToken cancellationToken)
        {
            var propertyTypes = await _propertyTypeRepository
                .GetPropertyTypeOptionsAsync(cancellationToken);

            var options = propertyTypes
                .Select(pt => new PropertyTypeOptionDTO
                {
                    Id = pt.Id,
                    Name = pt.Name,
                }).ToList();

            return options;
        }
    }
}
