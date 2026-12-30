using AutoMapper;
using DEDKR.DocumentManagement.WebAPI.Common.UnitOfWork.Contracts;
using DEDKR.DocumentManagement.WebAPI.DTOs.Document;
using DEDKR.DocumentManagement.WebAPI.Entities;
using DEDKR.DocumentManagement.WebAPI.Enums;
using DEDKR.DocumentManagement.WebAPI.Exceptions.Application;
using DEDKR.DocumentManagement.WebAPI.Models.File;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Infrastructure.Contracts;
using System.ComponentModel.DataAnnotations;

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

        private readonly IFileStorageService _fileStorageService;
        private readonly IFileTypeResolver _fileTypeResolver;

        private readonly IFileMetadataRepository _fileMetadataRepository;

        private readonly IFileAttachmentRepository _fileAttachmentRepository;

        private readonly ILogger<DocumentService> _logger;

        public DocumentService(
            IDocumentRepository documentRepository,
            IDocumentTypeRepository documentTypeRepository,
            IDocumentPersonRepository documentPersonRepository,
            IPersonService personService,
            IPropertyService propertyService,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IFileStorageService fileStorageService,
            IFileTypeResolver fileTypeResolver,
            IFileMetadataRepository fileMetadataRepository,
            IFileAttachmentRepository fileAttachmentRepository,
            ILogger<DocumentService> logger)
        {
            _documentRepository = documentRepository;

            _documentTypeRepository = documentTypeRepository;

            _documentPersonRepository = documentPersonRepository;

            _personService = personService;

            _propertyService = propertyService;

            _unitOfWork = unitOfWork;

            _mapper = mapper;
            _fileStorageService = fileStorageService;
            _fileTypeResolver = fileTypeResolver;
            _fileMetadataRepository = fileMetadataRepository;
            _fileAttachmentRepository = fileAttachmentRepository;
            _logger = logger;
        }

        private async Task SaveDocumentFilesAsync(
            long documentId,
            IEnumerable<IFormFile> files,
            FilePurpose filePurpose,
            ICollection<FileUploadResult> uploadedFiles,
            CancellationToken cancellationToken = default)
        {
            int sortOrder = 1;

            foreach (var file in files)
            {
                cancellationToken.ThrowIfCancellationRequested();

                // 1. Faylın tipini müəyyən edirik.
                var fileTypeResult = _fileTypeResolver.Resolve(file)
                    ?? throw new ValidationException(
                        "Faylın formatı dəstəklənmir və ya düzgün müəyyən edilə bilmədi.");

                // 2. Faylın kateqoriyasını müəyyən edirik.
                if (!Enum.TryParse<FileCategory>(
                        fileTypeResult.Category,
                        ignoreCase: true,
                        out var fileCategory) ||
                    !Enum.IsDefined(fileCategory) ||
                    (int)fileCategory <= 0)
                {
                    throw new ValidationException(
                        "Faylın kateqoriyası etibarsızdır və ya dəstəklənmir.");
                }

                // 3. Faylın formatını müəyyən edirik.
                if (!Enum.TryParse<FileFormat>(
                        fileTypeResult.Format,
                        ignoreCase: true,
                        out var fileFormat) ||
                    !Enum.IsDefined(fileFormat) ||
                    (int)fileFormat <= 0)
                {
                    throw new ValidationException(
                        "Faylın formatı etibarsızdır və ya dəstəklənmir.");
                }

                // 4. Faylın saxlanılması üçün parametrləri hazırlayırıq.
                var fileUploadParameters = new FileUploadParameters
                {
                    FileCategory = fileCategory,
                    FileOwnerType = FileOwnerType.Document,
                    FilePurpose = filePurpose,
                    File = file,
                    ResolvedFileType = fileTypeResult
                };

                // 5. Fiziki faylı diskdə saxlayırıq.
                var fileUploadResult = await _fileStorageService
                    .SaveAsync(
                        fileUploadParameters,
                        cancellationToken);

                // Rollback zamanı silinəcək faylların siyahısı.
                uploadedFiles.Add(fileUploadResult);

                // 6. Faylın metadata məlumatlarını manual formalaşdırırıq.
                var fileMetadata = new FileMetadata
                {
                    OriginalFileName = fileUploadResult.OriginalFileName,
                    StoredFileName = fileUploadResult.StoredFileName,
                    StorageKey = fileUploadResult.StorageKey,
                    ContentType = fileUploadResult.ContentType,
                    Extension = fileUploadResult.Extension,
                    SizeBytes = fileUploadResult.SizeBytes,
                    Checksum = fileUploadResult.Checksum,

                    StorageProvider = StorageProvider.Local,
                    FileCategory = fileCategory,
                    FileFormat = fileFormat
                };

                // 7. Metadata məlumatlarını DB-də saxlayırıq.
                long fileMetadataId = await _fileMetadataRepository
                    .AddFileMetadataAsync(
                        fileMetadata,
                        cancellationToken);

                // 8. Sənədlə fayl arasındakı əlaqəni formalaşdırırıq.
                var fileAttachment = new FileAttachment
                {
                    DocumentId = documentId,
                    FileMetadataId = fileMetadataId,
                    FileOwnerType = FileOwnerType.Document,
                    FilePurpose = filePurpose,

                    IsPrimary =
                        filePurpose == FilePurpose.PrimaryPropertyDocument &&
                        sortOrder == 1,

                    SortOrder = sortOrder
                };

                // 9. Sənədlə fayl arasındakı əlaqəni DB-də saxlayırıq.
                await _fileAttachmentRepository
                    .AddFileAttachmentAsync(
                        fileAttachment,
                        cancellationToken);

                sortOrder++;
            }
        }

        private async Task DeleteUploadedFilesAsync(
            IEnumerable<FileUploadResult> uploadedFiles)
        {
            foreach (var uploadedFile in uploadedFiles.Reverse())
            {
                try
                {
                    await _fileStorageService.DeleteAsync(
                        uploadedFile.StorageKey);
                }
                catch (Exception exception)
                {
                    _logger.LogError(
                        exception,
                        "Faylın silinməsi zamanı xəta baş verdi. StorageKey: {StorageKey}",
                        uploadedFile.StorageKey);
                }
            }
        }

        public async Task<long> CreateDocumentAsync(
            DocumentCreateDTO documentCreateDTO,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(documentCreateDTO);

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
            var document = _mapper.Map<Document>(
                documentCreateDTO);

            // Fiziki olaraq saxlanılmış faylların siyahısı.
            var uploadedFiles = new List<FileUploadResult>();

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
                foreach (var personDetail in documentCreateDTO.person_details)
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

                // 7. Əsas sənədin skan edilmiş nüsxələrini saxlayırıq.
                await SaveDocumentFilesAsync(
                    documentId,
                    documentCreateDTO.document_scanned_copies,
                    FilePurpose.PrimaryPropertyDocument,
                    uploadedFiles,
                    cancellationToken);
            }
            catch
            {
                // SQL əməliyyatlarını geri qaytarırıq.
                await _unitOfWork.RollbackAsync(
                    CancellationToken.None);

                // Fiziki faylları diskdən silirik.
                await DeleteUploadedFilesAsync(uploadedFiles);

                throw;
            }

            // 9. Bütün SQL əməliyyatlarını təsdiqləyirik.
            await _unitOfWork.CommitAsync(
                cancellationToken);

            return document.Id;
        }
    }
}