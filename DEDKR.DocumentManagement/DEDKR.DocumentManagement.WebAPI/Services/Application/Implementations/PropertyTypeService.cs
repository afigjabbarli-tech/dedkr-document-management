using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType;
using DEDKR.DocumentManagement.WebAPI.Exceptions.Application;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Repositories.Implementations;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class PropertyTypeService : IPropertyTypeService
    {
        private readonly IPropertyTypeRepository _propertyTypeRepository;
        private readonly IMapper _mapper;

        public PropertyTypeService(
            IPropertyTypeRepository propertyTypeRepository,
            IMapper mapper)
        {
            _propertyTypeRepository = propertyTypeRepository;
            _mapper = mapper;
        }

        // Əmlak növlərini seçim siyahısı şəklində qaytarır.
        public async Task<List<PropertyTypeOptionDTO>> GetPropertyTypeOptionsAsync(
            string? search,
            CancellationToken cancellationToken = default)
        {
            var propertyTypes = await _propertyTypeRepository
                .GetPropertyTypeOptionsAsync(
                    search,
                    cancellationToken);

            return _mapper.Map<List<PropertyTypeOptionDTO>>(propertyTypes);
        }

        // Seçilmiş əmlak növünə uyğun texniki xana qaydalarını qaytarır.
        public async Task<List<PropertyTypeFieldRuleDTO>> GetPropertyTypeFieldRulesAsync(
            long propertyTypeId,
            CancellationToken cancellationToken = default)
        {
            var fieldRules = await _propertyTypeRepository
                .GetPropertyTypeFieldRulesAsync(
                    propertyTypeId,
                    cancellationToken);

            if (fieldRules.Count == 0)
            {
                throw new NotFoundException(
                    "Seçilmiş əmlak növünə uyğun texniki xana qaydaları tapılmadı.");
            }

            return _mapper.Map<List<PropertyTypeFieldRuleDTO>>(fieldRules);
        }

        public async Task<List<PropertyTypeWithDocumentTypeCountDTO>>
                GetPropertyTypesWithDocumentTypeCountsAsync(
                    CancellationToken cancellationToken = default)
        {
            return await _propertyTypeRepository
                .GetPropertyTypesWithDocumentTypeCountsAsync(
                    cancellationToken);
        }
    }
}
