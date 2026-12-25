using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/document-types")]
    public class DocumentTypesController : ControllerBase
    {
        private readonly IDocumentTypeService _documentTypeService;
        public DocumentTypesController(IDocumentTypeService documentTypeService)
        {
            _documentTypeService = documentTypeService;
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
    }
}
