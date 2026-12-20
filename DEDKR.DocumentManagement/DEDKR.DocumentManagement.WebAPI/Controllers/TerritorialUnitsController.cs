using DEDKR.DocumentManagement.WebAPI.DTOs.TerritorialUnit;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/territorial-units")]
    public class TerritorialUnitsController : ControllerBase
    {
        private readonly ITerritorialUnitService
            _territorialUnitService;

        public TerritorialUnitsController(
            ITerritorialUnitService territorialUnitService)
        {
            _territorialUnitService =
                territorialUnitService;
        }

        [HttpGet("show-options")]
        public async Task<ActionResult<TerritorialUnitOptionsResponseDTO>>
            ShowOptions(
                [FromQuery] long? parentId = null,
                CancellationToken cancellationToken = default)
        {
            if (parentId.HasValue && parentId.Value <= 0)
            {
                return BadRequest(new
                {
                    message = "Ərazi vahidinin ID-si düzgün deyil."
                });
            }

            var response = await _territorialUnitService
                .GetTerritorialUnitOptionsAsync(
                    parentId,
                    cancellationToken);

            if (response is null)
            {
                return NotFound(new
                {
                    message = "İnzibati ərazi vahidi tapılmadı."
                });
            }

            return Ok(response);
        }
    }
}
