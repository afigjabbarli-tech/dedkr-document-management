using DEDKR.DocumentManagement.WebAPI.DTOs.StorageInstitution;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/storage-institutions")]
    public class StorageInstitutionsController : ControllerBase
    {
        private readonly IStorageInstitutionService _storageInstitutionService;

        public StorageInstitutionsController(
            IStorageInstitutionService storageInstitutionService)
        {
            _storageInstitutionService = storageInstitutionService;
        }

        [HttpPost("store")]
        public async Task<IActionResult> Store(
            [FromForm] StorageInstitutionCreateDTO storageInstitutionCreateDTO,
            CancellationToken cancellationToken)
        {
            var storageInstitutionUid = await _storageInstitutionService
                .CreateStorageInstitutionAsync(
                    storageInstitutionCreateDTO,
                    cancellationToken);

            return CreatedAtAction(
                nameof(ShowByUid),
                new { uid = storageInstitutionUid },
                new { uid = storageInstitutionUid });
        }

        [HttpGet("show/{uid:guid}")]
        public async Task<IActionResult> ShowByUid(
            [FromRoute] Guid uid,
            CancellationToken cancellationToken)
        {
            var storageInstitutionDetailDTO = await _storageInstitutionService
                .GetStorageInstitutionByUidAsync(uid, cancellationToken);

            return Ok(storageInstitutionDetailDTO);
        }

        [HttpGet("show-all")]
        public async Task<IActionResult> ShowAll(CancellationToken cancellationToken)
        {
            var storageInstitutionSummaryDTOs = await _storageInstitutionService
                .GetAllStorageInstitutionsAsync(cancellationToken);

            return Ok(storageInstitutionSummaryDTOs);
        }

        [HttpGet("show-options")]
        public async Task<IActionResult> ShowOptions(CancellationToken cancellationToken)
        {
            var storageInstitutionOptionDTOs = await _storageInstitutionService
                .GetStorageInstitutionOptionsAsync(cancellationToken);

            return Ok(storageInstitutionOptionDTOs);
        }

        [HttpDelete("destroy/{uid:guid}")]
        public async Task<IActionResult> Destroy(
            [FromRoute] Guid uid,
            CancellationToken cancellationToken)
        {
            await _storageInstitutionService
                .DeleteStorageInstitutionAsync(uid, cancellationToken);

            return NoContent();
        }

        [HttpPut("update/{uid:guid}")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid uid,
            [FromForm] StorageInstitutionUpdateDTO storageInstitutionUpdateDTO,
            CancellationToken cancellationToken)
        {
            var storageInstitutionDetailDTO = await _storageInstitutionService
                .UpdateStorageInstitutionAsync(
                    uid,
                    storageInstitutionUpdateDTO,
                    cancellationToken);

            return Ok(storageInstitutionDetailDTO);
        }
    }
}