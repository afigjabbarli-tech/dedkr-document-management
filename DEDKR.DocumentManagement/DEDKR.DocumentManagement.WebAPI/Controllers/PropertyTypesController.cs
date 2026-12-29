using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/property-types")]
    public class PropertyTypesController : ControllerBase
    {
        private readonly IPropertyTypeService _propertyTypeService;

        public PropertyTypesController(
            IPropertyTypeService propertyTypeService)
        {
            _propertyTypeService = propertyTypeService;
        }

        [HttpGet("show-options")]
        public async Task<IActionResult> GetPropertyTypeOptions(
            [FromQuery] string? search = null,
            CancellationToken cancellationToken = default)
        {
            var result = await _propertyTypeService
                .GetPropertyTypeOptionsAsync(
                    search,
                    cancellationToken);

            return Ok(result);
        }

        // Seçilmiş əmlak növünə uyğun texniki xana qaydalarını qaytarır.
        [HttpGet("{propertyTypeId:long}/field-rules")]
        public async Task<IActionResult> GetPropertyTypeFieldRules(
            [FromRoute] long propertyTypeId,
            CancellationToken cancellationToken = default)
        {
            var result = await _propertyTypeService
                .GetPropertyTypeFieldRulesAsync(
                    propertyTypeId,
                    cancellationToken);

            return Ok(result);
        }

        [HttpGet("with-document-type-counts")]
        public async Task<IActionResult>
            GetPropertyTypesWithDocumentTypeCountsAsync(
                CancellationToken cancellationToken = default)
        {
            var result = await _propertyTypeService
                .GetPropertyTypesWithDocumentTypeCountsAsync(
                    cancellationToken);

            return Ok(result);
        }
    }
}
