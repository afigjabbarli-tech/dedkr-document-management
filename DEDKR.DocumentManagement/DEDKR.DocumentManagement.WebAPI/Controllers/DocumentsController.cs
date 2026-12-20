using DEDKR.DocumentManagement.WebAPI.DTOs.Document;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/documents")]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentService _documentService;

        public DocumentsController(IDocumentService documentService)
        {
            _documentService = documentService;
        }

        [HttpPost("store")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Store(
            [FromForm] DocumentCreateDTO documentCreateDTO,
            CancellationToken cancellationToken)
        {
            await _documentService.CreateDocumentAsync(
                documentCreateDTO,
                cancellationToken);

            return StatusCode(StatusCodes.Status201Created, new
            {
                message = "Sənəd uğurla sistemə əlavə edildi."
            });
        }
    }
}