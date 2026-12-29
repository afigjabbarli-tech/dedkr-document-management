using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/document-types")]
    public class DocumentTypesController : ControllerBase
    {
        private readonly IDocumentTypeService _documentTypeService;

        public DocumentTypesController(
            IDocumentTypeService documentTypeService)
        {
            _documentTypeService = documentTypeService;
        }

        [HttpGet("main/show-options")]
        public async Task<IActionResult> GetMainDocumentTypeOptions(
            [FromQuery] string? search = null,
            CancellationToken cancellationToken = default)
        {
            var result = await _documentTypeService
                .GetMainDocumentTypeOptionsAsync(search, cancellationToken);

            return Ok(result);
        }

        [HttpGet("{parent_document_type_id:long}/subtypes/show-options")]
        public async Task<IActionResult> GetSubDocumentTypeOptions(
            [FromRoute] long parent_document_type_id,
            [FromQuery] string? search = null,
            CancellationToken cancellationToken = default)
        {
            var result = await _documentTypeService
                .GetSubDocumentTypeOptionsAsync(
                    parent_document_type_id,
                    search,
                    cancellationToken);

            return Ok(result);
        }

        [HttpGet("{document_type_id:long}/date-rule")]
        public async Task<IActionResult> GetDocumentDateRule(
            [FromRoute] long document_type_id,
            CancellationToken cancellationToken = default)
        {
            var result = await _documentTypeService
                .GetDocumentDateRuleAsync(
                    document_type_id,
                    cancellationToken);

            return Ok(result);
        }

        [HttpGet("{document_type_id:long}/number-rule")]
        public async Task<IActionResult> GetDocumentNumberRule(
            [FromRoute] long document_type_id,
            CancellationToken cancellationToken = default)
        {
            var result = await _documentTypeService
                .GetDocumentNumberRuleAsync(
                    document_type_id,
                    cancellationToken);

            return Ok(result);
        }

        // Seçilmiş sənəd növünə uyğun əmlak növlərini qaytarır.
        [HttpGet("{document_type_id:long}/property-types/show-options")]
        public async Task<IActionResult> GetPropertyTypeOptions(
            [FromRoute] long document_type_id,
            [FromQuery] string? search = null,
            CancellationToken cancellationToken = default)
        {
            var result = await _documentTypeService
                .GetPropertyTypeOptionsAsync(
                    document_type_id,
                    search,
                    cancellationToken);

            return Ok(result);
        }

        [HttpGet("main/with-details")]
        public async Task<IActionResult>
        GetMainDocumentTypesWithPropertyTypesAsync(
        [FromQuery]
        string? search = null,
        CancellationToken cancellationToken = default)
        {
            var result = await _documentTypeService
                .GetMainDocumentTypesWithPropertyTypesAsync
                    (search,
                    cancellationToken);

            return Ok(result);
        }
    }
}
