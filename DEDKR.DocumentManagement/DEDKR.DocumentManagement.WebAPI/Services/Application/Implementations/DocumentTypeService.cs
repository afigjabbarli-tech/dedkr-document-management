using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.DTOs.DocumentType;
using DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType;
using DEDKR.DocumentManagement.WebAPI.Exceptions.Application;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class DocumentTypeService : IDocumentTypeService
    {
        private readonly IDocumentTypeRepository _documentTypeRepository;
        private readonly IMapper _mapper;

        public DocumentTypeService(
            IDocumentTypeRepository documentTypeRepository,
            IMapper mapper)
        {
            _documentTypeRepository = documentTypeRepository;
            _mapper = mapper;
        }

        public async Task<List<MainDocumentTypeOptionDTO>> GetMainDocumentTypeOptionsAsync(
            string? search,
            CancellationToken cancellationToken = default)
        {
            return await _documentTypeRepository
                .GetMainDocumentTypeOptionsAsync(search, cancellationToken);
        }

        public async Task<List<SubDocumentTypeOptionDTO>> GetSubDocumentTypeOptionsAsync(
            long parentDocumentTypeId,
            string? search,
            CancellationToken cancellationToken = default)
        {
            return await _documentTypeRepository
                .GetSubDocumentTypeOptionsAsync(
                    parentDocumentTypeId,
                    search,
                    cancellationToken);
        }

        public async Task<DocumentDateRuleDTO> GetDocumentDateRuleAsync(
            long documentTypeId,
            CancellationToken cancellationToken = default)
        {
            var documentDateRule = await _documentTypeRepository
                .GetDocumentDateRuleAsync(
                    documentTypeId,
                    cancellationToken);

            if (documentDateRule is null)
            {
                throw new NotFoundException(
                    "Seçilmiş sənəd növünə uyğun tarix qaydası tapılmadı.");
            }

            return new DocumentDateRuleDTO
            {
                is_required = documentDateRule.IsRequired
            };
        }

        public async Task<DocumentNumberRuleDTO> GetDocumentNumberRuleAsync(
            long documentTypeId,
            CancellationToken cancellationToken = default)
        {
            var documentNumberRule = await _documentTypeRepository
                .GetDocumentNumberRuleAsync(
                    documentTypeId,
                    cancellationToken);

            if (documentNumberRule is null)
            {
                throw new NotFoundException(
                    "Seçilmiş sənəd növünə uyğun sənəd nömrəsi qaydası tapılmadı.");
            }

            return _mapper.Map<DocumentNumberRuleDTO>(documentNumberRule);
        }

        // Seçilmiş sənəd növünə uyğun əmlak növlərini qaytarır.
        public async Task<List<PropertyTypeOptionDTO>> GetPropertyTypeOptionsAsync(
            long documentTypeId,
            string? search,
            CancellationToken cancellationToken = default)
        {
            var propertyTypes = await _documentTypeRepository
                .GetPropertyTypeOptionsAsync(
                    documentTypeId,
                    search,
                    cancellationToken);

            return _mapper.Map<List<PropertyTypeOptionDTO>>(propertyTypes);
        }

        public async Task<List<MainDocumentTypeOptionDTO>>
        GetMainDocumentTypesWithPropertyTypesAsync(
        string? search = null,
        CancellationToken cancellationToken = default)
        {
            search = string.IsNullOrWhiteSpace(search)
                ? null
                : search.Trim();

            return await _documentTypeRepository
                .GetMainDocumentTypesWithPropertyTypesAsync(
                    search,
                    cancellationToken);
        }
    }
}