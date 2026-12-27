using DEDKR.DocumentManagement.WebAPI.DTOs.DocumentType;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class DocumentTypeService : IDocumentTypeService
    {
        private readonly IDocumentTypeRepository _documentTypeRepository;

        public DocumentTypeService(
            IDocumentTypeRepository documentTypeRepository)
        {
            _documentTypeRepository = documentTypeRepository;
        }

        public async Task<List<DocumentTypeOptionDTO>> GetDocumentTypeOptionsAsync(
            long? parentId = null,
            string? search = null,
            CancellationToken cancellationToken = default)
        {
            var documentTypes =
                await _documentTypeRepository.GetOptionsAsync(
                    parentId,
                    search,
                    cancellationToken);

            return documentTypes.Select(x => new DocumentTypeOptionDTO
            {
                Id = x.Id,
                Name = x.Name
            }).ToList();
        }
    }
}