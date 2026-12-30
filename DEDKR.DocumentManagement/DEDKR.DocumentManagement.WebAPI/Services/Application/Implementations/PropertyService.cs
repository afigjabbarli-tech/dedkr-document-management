using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.Document;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using System.ComponentModel.DataAnnotations;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public sealed class PropertyService : IPropertyService
    {
        private readonly IPropertyDetailRepository
            _propertyDetailRepository;

        private readonly IPropertyTechnicalDetailRepository
            _propertyTechnicalDetailRepository;

        private readonly IDocumentTypePropertyTypeRepository
            _documentTypePropertyTypeRepository;

        private readonly IMapper _mapper;

        public PropertyService(
            IPropertyDetailRepository propertyDetailRepository,
            IPropertyTechnicalDetailRepository propertyTechnicalDetailRepository,
            IDocumentTypePropertyTypeRepository documentTypePropertyTypeRepository,
            IMapper mapper)
        {
            _propertyDetailRepository =
                propertyDetailRepository;

            _propertyTechnicalDetailRepository =
                propertyTechnicalDetailRepository;

            _documentTypePropertyTypeRepository =
                documentTypePropertyTypeRepository;

            _mapper = mapper;
        }

        public async Task<long> CreatePropertyAsync(
            long documentId,
            long documentTypeId,
            PropertyDetailCreateDTO propertyDetailCreateDTO,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(
                propertyDetailCreateDTO);

            // 1. Əmlak növünün sənəd növünə uyğunluğunu yoxlayırıq.
            var isPropertyTypeAllowed =
                await _documentTypePropertyTypeRepository
                    .IsPropertyTypeAllowedForDocumentTypeAsync(
                        documentTypeId,
                        propertyDetailCreateDTO.property_type_id,
                        cancellationToken);

            if (!isPropertyTypeAllowed)
            {
                throw new ValidationException(
                    "Seçilmiş əmlak növü sənəd növünə uyğun deyil.");
            }

            // 2. Əmlakın əsas məlumatlarını map edirik.
            var propertyInformation =
                _mapper.Map<PropertyInformation>(
                    propertyDetailCreateDTO);

            // 3. Əmlakı sənədlə əlaqələndiririk.
            propertyInformation.DocumentId = documentId;

            // 4. Əmlakın əsas məlumatlarını əlavə edirik.
            var propertyInformationId =
                await _propertyDetailRepository
                    .AddPropertyInformationAsync(
                        propertyInformation,
                        cancellationToken);

            // 5. Texniki məlumatların mövcudluğunu yoxlayırıq.
            if (propertyDetailCreateDTO.technical_details
                is not null)
            {
                var propertyTechnicalDetail =
                    _mapper.Map<PropertyTechnicalDetail>(
                        propertyDetailCreateDTO.technical_details);

                // 6. Texniki məlumatları əmlakla əlaqələndiririk.
                propertyTechnicalDetail.PropertyInformationId =
                    propertyInformationId;

                // 7. Texniki məlumatları əlavə edirik.
                await _propertyTechnicalDetailRepository
                    .AddPropertyTechnicalDetailAsync(
                        propertyTechnicalDetail,
                        cancellationToken);
            }

            return propertyInformationId;
        }
    }
}