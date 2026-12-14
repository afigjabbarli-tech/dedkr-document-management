using DEDKR.DocumentManagement.WebAPI.DTOs.Source;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/sources")]
    public class SourcesController : ControllerBase
    {
        private readonly ISourceService _sourceService;

        public SourcesController(ISourceService sourceService)
        {
            _sourceService = sourceService;
        }

        [HttpPost("store")]
        public async Task<IActionResult> Store(
            [FromForm] SourceCreateDTO sourceCreateDTO,
            CancellationToken cancellationToken)
        {
            var sourceUid = await _sourceService
                .CreateSourceAsync(
                    sourceCreateDTO,
                    cancellationToken);

            return CreatedAtAction(
                nameof(ShowByUid),
                new { uid = sourceUid },
                new { uid = sourceUid });
        }

        [HttpGet("show/{uid:guid}")]
        public async Task<IActionResult> ShowByUid(
            [FromRoute] Guid uid,
            CancellationToken cancellationToken)
        {
            var sourceDetailDTO = await _sourceService
                .GetSourceByUidAsync(uid, cancellationToken);

            return Ok(sourceDetailDTO);
        }

        [HttpGet("show-all")]
        public async Task<IActionResult> ShowAll(
            CancellationToken cancellationToken)
        {
            var sourceSummaryDTOs = await _sourceService
                .GetAllSourcesAsync(cancellationToken);

            return Ok(sourceSummaryDTOs);
        }

        [HttpGet("show-options")]
        public async Task<IActionResult> ShowOptions(
            CancellationToken cancellationToken)
        {
            var sourceOptionDTOs = await _sourceService
                .GetSourceOptionsAsync(cancellationToken);

            return Ok(sourceOptionDTOs);
        }

        [HttpDelete("destroy/{uid:guid}")]
        public async Task<IActionResult> Destroy(
            [FromRoute] Guid uid,
            CancellationToken cancellationToken)
        {
            await _sourceService
                .DeleteSourceAsync(uid, cancellationToken);

            return NoContent();
        }

        [HttpPut("update/{uid:guid}")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid uid,
            [FromForm] SourceUpdateDTO sourceUpdateDTO,
            CancellationToken cancellationToken)
        {
            var sourceDetailDTO = await _sourceService
                .UpdateSourceAsync(
                    uid,
                    sourceUpdateDTO,
                    cancellationToken);

            return Ok(sourceDetailDTO);
        }
    }
}
