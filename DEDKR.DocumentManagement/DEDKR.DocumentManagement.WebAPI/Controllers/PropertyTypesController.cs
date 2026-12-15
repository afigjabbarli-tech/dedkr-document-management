using DEDKR.DocumentManagement.WebAPI.DTOs.PropertyType;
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

        [HttpPost("store")]
        public async Task<IActionResult> Store(
            [FromForm] PropertyTypeCreateDTO propertyTypeCreateDTO,
            CancellationToken cancellationToken)
        {
            var propertyTypeUid = await _propertyTypeService
                .CreatePropertyTypeAsync(
                    propertyTypeCreateDTO,
                    cancellationToken);

            return CreatedAtAction(
                nameof(ShowByUid),
                new { uid = propertyTypeUid },
                new { uid = propertyTypeUid });
        }

        [HttpGet("show/{uid:guid}")]
        public async Task<IActionResult> ShowByUid(
            [FromRoute] Guid uid,
            CancellationToken cancellationToken)
        {
            var propertyTypeDetailDTO = await _propertyTypeService
                .GetPropertyTypeByUidAsync(uid, cancellationToken);

            return Ok(propertyTypeDetailDTO);
        }

        [HttpGet("show-all")]
        public async Task<IActionResult> ShowAll(
            CancellationToken cancellationToken)
        {
            var propertyTypeSummaryDTOs = await _propertyTypeService
                .GetAllPropertyTypesAsync(cancellationToken);

            return Ok(propertyTypeSummaryDTOs);
        }

        [HttpGet("show-options")]
        public async Task<IActionResult> ShowOptions(
            CancellationToken cancellationToken)
        {
            var propertyTypeOptionDTOs = await _propertyTypeService
                .GetPropertyTypeOptionsAsync(cancellationToken);

            return Ok(propertyTypeOptionDTOs);
        }

        [HttpDelete("destroy/{uid:guid}")]
        public async Task<IActionResult> Destroy(
            [FromRoute] Guid uid,
            CancellationToken cancellationToken)
        {
            await _propertyTypeService
                .DeletePropertyTypeAsync(uid, cancellationToken);

            return NoContent();
        }

        //[HttpPut("update/{uid:guid}")]
        //public async Task<IActionResult> Update(
        //    [FromRoute] Guid uid,
        //    [FromForm] PropertyTypeUpdateDTO propertyTypeUpdateDTO,
        //    CancellationToken cancellationToken)
        //{
        //    var propertyTypeDetailDTO = await _propertyTypeService
        //        .UpdatePropertyTypeAsync(
        //            uid,
        //            propertyTypeUpdateDTO,
        //            cancellationToken);

        //    return Ok(propertyTypeDetailDTO);
        //}
    }
}
