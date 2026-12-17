using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/storage-locations")]
    public class StorageLocationsController : ControllerBase
    {
        private readonly IStorageLocationService _storageLocationService;

        public StorageLocationsController(
            IStorageLocationService storageLocationService)
        {
            _storageLocationService = storageLocationService;
        }

        [HttpGet("show-options")]
        public async Task<IActionResult> ShowOptions(
            CancellationToken cancellationToken = default)
        {
            var options = await _storageLocationService
                .GetStorageLocationOptionsAsync(cancellationToken);

            return Ok(options);
        }
    }
}