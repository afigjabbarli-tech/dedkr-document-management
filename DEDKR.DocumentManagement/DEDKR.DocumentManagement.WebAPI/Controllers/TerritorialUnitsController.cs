using DEDKR.DocumentManagement.WebAPI.DTOs.TerritorialUnit;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DEDKR.DocumentManagement.WebAPI.Controllers;

[ApiController]
[Route("api/v1/territorial-units")]
public sealed class TerritorialUnitsController(
        ITerritorialUnitService territorialUnitService)
        : ControllerBase
{
    [HttpGet("show-options")]
    public async Task<ActionResult<List<TerritorialUnitOptionDTO>>>
        GetTerritorialUnitOptions(
            [FromQuery, StringLength(500)] string? search = null,
            CancellationToken cancellationToken = default)
    {
        var territorialUnits =
            await territorialUnitService.GetTerritorialUnitOptionsAsync(
                search,
                cancellationToken);

        return Ok(territorialUnits);
    }
}