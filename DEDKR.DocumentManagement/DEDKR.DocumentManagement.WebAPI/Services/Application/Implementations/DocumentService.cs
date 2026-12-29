using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.Common.UnitOfWork.Contracts;
using DEDKR.DocumentManagement.WebAPI.DTOs.Document;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Exceptions.Application;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public sealed class DocumentService : IDocumentService
    {
        private readonly IDocumentRepository _documentRepository;

        private readonly IDocumentTypeRepository
            _documentTypeRepository;

        private readonly IDocumentPersonRepository
            _documentPersonRepository;

        private readonly IPersonService _personService;

        private readonly IPropertyService _propertyService;

        private readonly IUnitOfWork _unitOfWork;

        private readonly IMapper _mapper;

        public DocumentService(
            IDocumentRepository documentRepository,
            IDocumentTypeRepository documentTypeRepository,
            IDocumentPersonRepository documentPersonRepository,
            IPersonService personService,
            IPropertyService propertyService,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _documentRepository = documentRepository;

            _documentTypeRepository = documentTypeRepository;

            _documentPersonRepository = documentPersonRepository;

            _personService = personService;

            _propertyService = propertyService;

            _unitOfWork = unitOfWork;

            _mapper = mapper;
        }

        public async Task<long> CreateDocumentAsync(
            DocumentCreateDTO documentCreateDTO,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(
                documentCreateDTO);

            // 1. Sənəd növünün mövcudluğunu yoxlayırıq.
            var documentType = await _documentTypeRepository
                .GetChildDocumentTypeByIdAsync(
                    documentCreateDTO.document_type_id,
                    cancellationToken);

            if (documentType is null)
            {
                throw new NotFoundException(
                    "Sənəd növü tapılmadı.");
            }

            // 2. Sənəd məlumatlarını map edirik.
            var document =
                _mapper.Map<Document>(documentCreateDTO);

            // 3. Transaction başladırıq.
            await _unitOfWork.BeginTransactionAsync(
                cancellationToken);

            try
            {
                // 4. Sənədi yaradırıq.
                var documentId = await _documentRepository
                    .AddDocumentAsync(
                        document,
                        cancellationToken);

                // 5. Şəxsləri yaradırıq və sənədlə əlaqələndiririk.
                foreach (var personDetail in
                    documentCreateDTO.person_details)
                {
                    var personId = await _personService
                        .CreatePersonAsync(
                            personDetail,
                            cancellationToken);

                    var documentPerson = new DocumentPerson
                    {
                        DocumentId = documentId,
                        PersonId = personId
                    };

                    await _documentPersonRepository
                        .AddDocumentPersonAsync(
                            documentPerson,
                            cancellationToken);
                }

                // 6. Əmlak məlumatlarını yaradırıq.
                if (documentCreateDTO.property_detail is not null)
                {
                    await _propertyService.CreatePropertyAsync(
                        documentId,
                        document.DocumentTypeId,
                        documentCreateDTO.property_detail,
                        cancellationToken);
                }

                // 7. Bütün əməliyyatları təsdiqləyirik.
                await _unitOfWork.CommitAsync(
                    cancellationToken);

                return documentId;
            }
            catch
            {
                await _unitOfWork.RollbackAsync(
                    CancellationToken.None);

                throw;
            }
        }
    }
}