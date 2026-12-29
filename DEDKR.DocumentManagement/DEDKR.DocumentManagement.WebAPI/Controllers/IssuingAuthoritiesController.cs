using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/issuing-authorities")]
    public class IssuingAuthoritiesController : ControllerBase
    {
        private readonly IIssuingAuthorityService _issuingAuthorityService;
        private readonly IIssuingAuthorityCategoryService _issuingAuthorityCategoryService;

        public IssuingAuthoritiesController(
            IIssuingAuthorityService issuingAuthorityService, IIssuingAuthorityCategoryService issuingAuthorityCategoryService)
        {
            _issuingAuthorityService = issuingAuthorityService;
            _issuingAuthorityCategoryService = issuingAuthorityCategoryService;
        }

        [HttpGet("{document_type_id:long}/show-options")]
        public async Task<IActionResult> GetIssuingAuthorityOptions(
            [FromRoute]
            long document_type_id,
            [FromQuery]
            string? search = null,
            CancellationToken cancellationToken = default)
        {
            var result = await _issuingAuthorityService
                .GetIssuingAuthorityOptionsAsync(
                    document_type_id,
                    search,
                    cancellationToken);

            return Ok(result);
        }

        [HttpGet("with-authority-counts")]
        public async Task<IActionResult> GetCategoriesWithAuthorityCountsAsync(
            CancellationToken cancellationToken = default)
        {
            var result = await _issuingAuthorityCategoryService
                .GetCategoriesWithAuthorityCountsAsync(cancellationToken);

            return Ok(result);
        }
    }
}