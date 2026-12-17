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
        public async Task<IActionResult> ShowOptions(CancellationToken cancellationToken)
        {
            var options = await _propertyTypeService
                .GetPropertyTypeOptionsAsync(cancellationToken);

            return Ok(options);
        }
    }
}
