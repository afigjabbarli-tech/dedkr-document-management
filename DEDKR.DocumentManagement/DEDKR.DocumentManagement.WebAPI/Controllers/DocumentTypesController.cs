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
        private readonly IDocumentTypeFieldService _documentTypeFieldService;

        public DocumentTypesController(
            IDocumentTypeService documentTypeService, IDocumentTypeFieldService documentTypeFieldService)
        {
            _documentTypeService = documentTypeService;
            _documentTypeFieldService = documentTypeFieldService;
        }

        [HttpGet("show-options")]
        public async Task<IActionResult> ShowOptions(
            CancellationToken cancellationToken)
        {
            var options = await _documentTypeService
                .GetDocumentTypeOptionsAsync(cancellationToken);

            return Ok(options);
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