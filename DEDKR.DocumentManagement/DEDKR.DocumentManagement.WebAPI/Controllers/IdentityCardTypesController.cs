using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/identity-card-types")]
    public class IdentityCardTypesController : ControllerBase
    {
        private readonly IIdentityCardTypeService _identityCardTypeService;

        public IdentityCardTypesController(
            IIdentityCardTypeService identityCardTypeService)
        {
            _identityCardTypeService = identityCardTypeService;
        }

        [HttpGet("show-options")]
        public async Task<IActionResult> GetIdentityCardTypeOptions(
            CancellationToken cancellationToken = default)
        {
            var result = await _identityCardTypeService
                .GetIdentityCardTypeOptionsAsync(cancellationToken);

            return Ok(result);
        }
    }
}
