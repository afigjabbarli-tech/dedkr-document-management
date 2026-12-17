using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/issuing-authorities")]
    public class IssuingAuthoritiesController : ControllerBase
    {
        private readonly IIssuingAuthorityService _issuingAuthorityService;
        public IssuingAuthoritiesController(IIssuingAuthorityService issuingAuthorityService)
        {
            _issuingAuthorityService = issuingAuthorityService;
        }

        [HttpGet("show-options")]
        public async Task<IActionResult> ShowOptions(
            CancellationToken cancellationToken = default)
        {
            var options = await _issuingAuthorityService
                .GetIssuingAuthorityOptionsAsync(cancellationToken);

            return Ok(options);
        }
    }
}
