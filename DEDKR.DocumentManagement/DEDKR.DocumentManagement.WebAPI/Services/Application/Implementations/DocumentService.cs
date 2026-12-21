using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.Common.UnitOfWork.Contracts;
using DEDKR.DocumentManagement.WebAPI.DTOs.Document;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Enums;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class DocumentService : IDocumentService
    {
        private readonly IDocumentTypeRepository _documentTypeRepository;
        private readonly IDocumentRepository _documentRepository;
        private readonly IPersonTypeRepository _personTypeRepository;
        private readonly IIndividualRepository _individualRepository;
        private readonly ILegalEntityRepository _legalEntityRepository;
        private readonly IDocumentPersonRepository _documentPersonRepository;
        private readonly IPropertyTypeRepository _propertyTypeRepository;
        private readonly ITerritorialUnitRepository _territorialUnitRepository;
        private readonly IPropertyDetailRepository _propertyDetailRepository;
        private readonly IPropertyTechnicalDetailRepository _propertyTechnicalDetailRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DocumentService> _logger;

        public DocumentService(
            IDocumentTypeRepository documentTypeRepository,
            IDocumentRepository documentRepository,
            IPersonTypeRepository personTypeRepository,
            IIndividualRepository individualRepository,
            ILegalEntityRepository legalEntityRepository,
            IDocumentPersonRepository documentPersonRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            ILogger<DocumentService> logger,
            IPropertyTypeRepository propertyTypeRepository,
            ITerritorialUnitRepository territorialUnitRepository,
            IPropertyDetailRepository propertyDetailRepository,
            IPropertyTechnicalDetailRepository propertyTechnicalDetailRepository)
        {
            _documentTypeRepository = documentTypeRepository;
            _documentRepository = documentRepository;
            _personTypeRepository = personTypeRepository;
            _individualRepository = individualRepository;
            _legalEntityRepository = legalEntityRepository;
            _documentPersonRepository = documentPersonRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _propertyTypeRepository = propertyTypeRepository;
            _territorialUnitRepository = territorialUnitRepository;
            _propertyDetailRepository = propertyDetailRepository;
            _propertyTechnicalDetailRepository = propertyTechnicalDetailRepository;
        }

        public async Task<long> CreateDocumentAsync(
            DocumentCreateDTO documentCreateDTO,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(documentCreateDTO);

            // Document type validation
            await ValidateDocumentTypeAsync(
                documentCreateDTO.document_type_id,
                cancellationToken);

            // Person validation
            await ValidatePersonsAsync(
                documentCreateDTO.persons,
                cancellationToken);

            // Property validation
            await ValidatePropertyDetailAsync(
                documentCreateDTO.document_type_id,
                documentCreateDTO.property_detail,
                cancellationToken);

            // Document mapping
            var document = _mapper.Map<Document>(documentCreateDTO);

            // Begin transaction
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                // Document details
                var documentId = await _documentRepository
                    .AddDocumentAsync(document, cancellationToken);

                // Person details
                await CreateDocumentPersonsAsync(
                    documentId,
                    documentCreateDTO.persons,
                    cancellationToken);

                // Property and technical details
                if (documentCreateDTO.property_detail is not null)
                {
                    await CreatePropertyDetailAsync(
                        documentId,
                        documentCreateDTO.property_detail,
                        cancellationToken);
                }


                // Property technical details

                // Special fields

                // File metadata

                cancellationToken.ThrowIfCancellationRequested();

                await _unitOfWork.CommitAsync(CancellationToken.None);

                return documentId;
            }
            catch
            {
                try
                {
                    await _unitOfWork.RollbackAsync(
                        CancellationToken.None);
                }
                catch (Exception rollbackException)
                {
                    _logger.LogError(
                        rollbackException,
                        "Transaction geri qaytarılarkən xəta baş verdi.");
                }

                throw;
            }
        }

        private async Task CreatePropertyDetailAsync(
            long documentId,
            PropertyDetailCreateDTO propertyDetailCreateDTO,
            CancellationToken cancellationToken)
        {
            // Property detail mapping
            var propertyDetail = _mapper.Map<PropertyDetail>(
                propertyDetailCreateDTO);

            propertyDetail.DocumentId = documentId;

            // Add property detail
            var propertyDetailId = await _propertyDetailRepository
                .AddPropertyDetailAsync(
                    propertyDetail,
                    cancellationToken);

            // Property technical details
            if (propertyDetailCreateDTO.technical_details is not null)
            {
                var technicalDetail =
                    _mapper.Map<PropertyTechnicalDetail>(
                        propertyDetailCreateDTO.technical_details);

                technicalDetail.PropertyDetailId = propertyDetailId;

                await _propertyTechnicalDetailRepository
                    .AddPropertyTechnicalDetailAsync(
                        technicalDetail,
                        cancellationToken);
            }
        }

        private async Task ValidateDocumentTypeAsync(
            long documentTypeId,
            CancellationToken cancellationToken)
        {
            var documentType = await _documentTypeRepository
                .GetByIdAsync(documentTypeId, cancellationToken);

            if (documentType is null)
            {
                throw new KeyNotFoundException(
                    "Sənəd növü tapılmadı.");
            }

            var hasChildren = await _documentTypeRepository
                .HasChildrenAsync(documentTypeId, cancellationToken);

            if (hasChildren is null)
            {
                throw new KeyNotFoundException(
                    "Sənəd növü tapılmadı.");
            }

            if (hasChildren is true)
            {
                throw new InvalidOperationException(
                    "Seçilmiş sənəd növünün alt növləri mövcuddur. " +
                    "Yekun sənəd növü seçilməlidir.");
            }
        }

        private async Task ValidatePersonsAsync(
            List<DocumentPersonCreateDTO> persons,
            CancellationToken cancellationToken)
        {
            if (persons is null || persons.Count == 0)
            {
                throw new InvalidOperationException(
                    "Sənədə ən azı bir şəxs əlavə edilməlidir.");
            }

            var validatedPersonTypeIds = new HashSet<long>();

            foreach (var person in persons)
            {
                if (validatedPersonTypeIds.Add(person.person_type_id))
                {
                    var personType = await _personTypeRepository
                        .GetByIdAsync(
                            person.person_type_id,
                            cancellationToken);

                    if (personType is null)
                    {
                        throw new KeyNotFoundException(
                            "Şəxs növü tapılmadı.");
                    }
                }

                switch ((PersonTypeEnum)person.person_type_id)
                {
                    case PersonTypeEnum.Individual:

                        if (person.individual is null)
                        {
                            throw new InvalidOperationException(
                                "Fiziki şəxs məlumatları təqdim edilməyib.");
                        }

                        if (person.legal_entity is not null)
                        {
                            throw new InvalidOperationException(
                                "Fiziki şəxs üçün hüquqi şəxs məlumatları " +
                                "təqdim edilə bilməz.");
                        }

                        break;

                    case PersonTypeEnum.LegalEntity:

                        if (person.legal_entity is null)
                        {
                            throw new InvalidOperationException(
                                "Hüquqi şəxs məlumatları təqdim edilməyib.");
                        }

                        if (person.individual is not null)
                        {
                            throw new InvalidOperationException(
                                "Hüquqi şəxs üçün fiziki şəxs məlumatları " +
                                "təqdim edilə bilməz.");
                        }

                        break;

                    default:
                        throw new InvalidOperationException(
                            "Dəstəklənməyən şəxs növü.");
                }
            }
        }

        private async Task CreateDocumentPersonsAsync(
            long documentId,
            List<DocumentPersonCreateDTO> persons,
            CancellationToken cancellationToken)
        {
            foreach (var person in persons)
            {
                var documentPerson = new DocumentPerson
                {
                    DocumentId = documentId,
                    PersonTypeId = person.person_type_id
                };

                switch ((PersonTypeEnum)person.person_type_id)
                {
                    case PersonTypeEnum.Individual:

                        var individual = _mapper.Map<Individual>(
                            person.individual!);

                        documentPerson.IndividualId =
                            await _individualRepository.AddIndividualAsync(
                                individual,
                                cancellationToken);

                        break;

                    case PersonTypeEnum.LegalEntity:

                        var legalEntity = _mapper.Map<LegalEntity>(
                            person.legal_entity!);

                        documentPerson.LegalEntityId =
                            await _legalEntityRepository.AddLegalEntityAsync(
                                legalEntity,
                                cancellationToken);

                        break;

                    default:
                        throw new InvalidOperationException(
                            "Dəstəklənməyən şəxs növü.");
                }

                await _documentPersonRepository
                    .AddDocumentPersonAsync(
                        documentPerson,
                        cancellationToken);
            }
        }

        private async Task ValidatePropertyDetailAsync(long documentTypeId,
            PropertyDetailCreateDTO? propertyDetail,
            CancellationToken cancellationToken)
        {
            if (propertyDetail is null)
            {
                return;
            }

            // Property type validation
            var propertyType = await _propertyTypeRepository
                .GetByIdAsync(
                    propertyDetail.property_type_id,
                    cancellationToken);

            if (propertyType is null)
            {
                throw new KeyNotFoundException(
                    "Əmlak növü tapılmadı.");
            }

            // Territorial unit validation
            var territorialUnit = await _territorialUnitRepository
                .GetByIdAsync(
                    propertyDetail.territorial_unit_id,
                    cancellationToken);

            if (territorialUnit is null)
            {
                throw new KeyNotFoundException(
                    "İnzibati ərazi vahidi tapılmadı.");
            }

            // Document type and property type relationship validation
            var isAllowed = await _propertyTypeRepository
                .IsAllowedForDocumentTypeAsync(
                    propertyDetail.property_type_id,
                    documentTypeId,
                    cancellationToken);

            if (!isAllowed)
            {
                throw new InvalidOperationException(
                    "Seçilmiş əmlak növü sənəd növünə uyğun deyil.");
            }

            // Property technical details validation
            if (propertyDetail.technical_details is null)
            {
                return;
            }
        }
    }
}