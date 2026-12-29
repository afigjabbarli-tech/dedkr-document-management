using DEDKR.DocumentManagement.WebAPI.DTOs.Street;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/streets")]
    public sealed class StreetsController(
        IStreetService streetService)
        : ControllerBase
    {
        [HttpGet("{region_kod:long}/show-options")]
        public async Task<ActionResult<List<StreetOptionDTO>>>
            GetStreetOptions(
                [FromRoute]
                long region_kod,

                [FromQuery]
                string? search = null,

                CancellationToken cancellationToken = default)
        {
            var streets = await streetService.GetStreetOptionsAsync(
                region_kod,
                search,
                cancellationToken);

            return Ok(streets);
        }
    }
}