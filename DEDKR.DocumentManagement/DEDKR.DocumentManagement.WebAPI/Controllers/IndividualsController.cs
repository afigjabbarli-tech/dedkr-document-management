using DEDKR.DocumentManagement.WebAPI.DTOs.Individual;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/individuals")]
    public class IndividualsController : ControllerBase
    {
        private readonly IIndividualService _individualService;

        public IndividualsController(
            IIndividualService individualService)
        {
            _individualService = individualService;
        }

        // FİN kodu əsasında fiziki şəxsin məlumatlarını qaytarır.
        [HttpPost("search-by-fin")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> GetIndividualByFin(
            [FromBody] IndividualSearchDTO request,
            CancellationToken cancellationToken = default)
        {
            var result = await _individualService
                .GetIndividualByFinAsync(request.fin, cancellationToken);

            return Ok(result);
        }
    }
}
