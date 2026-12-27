using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/property-types")]
    public class PropertyTypesController : ControllerBase
    {
        private readonly IPropertyTypeService _propertyTypeService;
        public PropertyTypesController(IPropertyTypeService propertyTypeService)
        {
              _propertyTypeService = propertyTypeService;
        }

        [HttpGet("show-options")]
        public async Task<IActionResult> ShowOptions(
            [FromQuery] string? search = null,
            CancellationToken cancellationToken = default)
        {
            var result =
                await _propertyTypeService.GetPropertyTypeOptionsAsync(
                    search,
                    cancellationToken);

            return Ok(result);
        }
    }
}
