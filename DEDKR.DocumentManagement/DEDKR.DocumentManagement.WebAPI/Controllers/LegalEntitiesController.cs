using DEDKR.DocumentManagement.WebAPI.DTOs.LegalEntity;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/legal-entities")]
    public class LegalEntitiesController : ControllerBase
    {
        private readonly ILegalEntityService _legalEntityService;

        public LegalEntitiesController(
            ILegalEntityService legalEntityService)
        {
            _legalEntityService = legalEntityService;
        }

        // VÖEN əsasında hüquqi şəxsin məlumatlarını qaytarır.
        [HttpPost("search-by-tin")]
        [ResponseCache(
            NoStore = true,
            Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> GetLegalEntityByTin(
            [FromBody] LegalEntitySearchDTO request,
            CancellationToken cancellationToken = default)
        {
            var result = await _legalEntityService
                .GetLegalEntityByTinAsync(
                    request.tin,
                    cancellationToken);

            return Ok(result);
        }
    }
}
