using DEDKR.DocumentManagement.WebAPI.DTOs.DocumentType;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class DocumentTypeService : IDocumentTypeService
    {
        private readonly IDocumentTypeRepository _documentTypeRepository;
        public DocumentTypeService(IDocumentTypeRepository documentTypeRepository)
        {
              _documentTypeRepository = documentTypeRepository;
        }

        public async Task<List<DocumentTypeOptionDTO>> GetDocumentTypeOptionsAsync(
            CancellationToken cancellationToken)
        {
            var documentTypes = await _documentTypeRepository
                .GetAllDocumentTypesAsync(cancellationToken);

            var options = documentTypes.Select(dt => new DocumentTypeOptionDTO
            {
                Id = dt.Id,
                Name = dt.Name,
            }).ToList();

            return options;
        }
    }
}
