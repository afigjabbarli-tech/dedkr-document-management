using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Implementations;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/document-types")]
    public class DocumentTypesController : ControllerBase
    {
        private readonly IDocumentTypeService _documentTypeService;
<<<<<<< HEAD
        private readonly IDocumentTypeFieldService _documentTypeFieldService;

        public DocumentTypesController(
            IDocumentTypeService documentTypeService, IDocumentTypeFieldService documentTypeFieldService)
=======
        public DocumentTypesController(IDocumentTypeService documentTypeService)
>>>>>>> 1531ccf084a113926a4f340bdc5e2edfe87a64aa
        {
            _documentTypeService = documentTypeService;
            _documentTypeFieldService = documentTypeFieldService;
        }

        [HttpGet("show-options")]
        public async Task<IActionResult> ShowOptions([FromQuery] long? parentId = null,
            [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        {
            var result = await _documentTypeService.GetDocumentTypeOptionsAsync(
                parentId,
                search,
                cancellationToken);

            return Ok(result);
        }

        [HttpGet("{documentTypeId:long}/special-fields")]
        public async Task<IActionResult> ShowSpecialFields(
    [FromRoute] long documentTypeId,
    CancellationToken cancellationToken)
        {
            var fields = await _documentTypeFieldService
                .GetByDocumentTypeIdAsync(
                    documentTypeId,
                    cancellationToken);

            return Ok(fields);
        }
    }
}
