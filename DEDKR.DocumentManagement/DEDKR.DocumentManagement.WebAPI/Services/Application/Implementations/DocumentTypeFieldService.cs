using DEDKR.DocumentManagement.WebAPI.DTOs.DocumentTypeField;
using DEDKR.DocumentManagement.WebAPI.Repositories.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;

namespace DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations
{
    public class DocumentTypeFieldService : IDocumentTypeFieldService
    {
        private readonly IDocumentTypeFieldRepository
            _documentTypeFieldRepository;

        public DocumentTypeFieldService(
            IDocumentTypeFieldRepository documentTypeFieldRepository)
        {
            _documentTypeFieldRepository = documentTypeFieldRepository;
        }

        public async Task<List<DocumentTypeFieldOptionDTO>>
            GetByDocumentTypeIdAsync(
                long documentTypeId,
                CancellationToken cancellationToken = default)
        {
            var fields = await _documentTypeFieldRepository
                .GetByDocumentTypeIdAsync(
                    documentTypeId,
                    cancellationToken);

            return fields.Select(field => new DocumentTypeFieldOptionDTO
            {
                document_type_field_id = field.Id,
                code = field.Code,
                name = field.Name,
                data_type = field.DataType,
                input_type = field.UiControl,
                is_required = field.IsRequired,
                display_order = field.DisplayOrder
            }).ToList();
        }
    }
}
