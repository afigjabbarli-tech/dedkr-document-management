using DEDKR.DocumentManagement.WebAPI.DTOs.IssuingAuthorityCategory;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/issuing-authority-categories")]
    public class IssuingAuthorityCategoriesController : ControllerBase
    {
        private readonly IIssuingAuthorityCategoryService
            _issuingAuthorityCategoryService;

        public IssuingAuthorityCategoriesController(
            IIssuingAuthorityCategoryService issuingAuthorityCategoryService)
        {
            _issuingAuthorityCategoryService =
                issuingAuthorityCategoryService;
        }

        [HttpGet("show-options")]
        public async Task<ActionResult<List<IssuingAuthorityCategoryOptionDTO>>> ShowOptions(
            CancellationToken cancellationToken = default)
        {
            var options = await _issuingAuthorityCategoryService
                .GetIssuingAuthorityCategoryOptionsAsync(cancellationToken);

            return Ok(options);
        }
    }
}
