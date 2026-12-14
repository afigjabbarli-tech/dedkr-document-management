using DEDKR.DocumentManagement.WebAPI.DTOs.SourceCategory;
using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/source-categories")]
    public class SourceCategoriesController : ControllerBase
    {
        private readonly ISourceCategoryService _sourceCategoryService;
        public SourceCategoriesController(ISourceCategoryService sourceCategoryService)
        {
            _sourceCategoryService = sourceCategoryService;
        }

        [HttpPost("store")]
        public async Task<IActionResult> Store([FromForm] SourceCategoryCreateDTO sourceCategoryCreateDTO,
            CancellationToken cancellationToken)
        {
            var sourceCategoryUid = await _sourceCategoryService
                .CreateSourceCategoryAsync(
                sourceCategoryCreateDTO,
                cancellationToken);

            return CreatedAtAction(
                nameof(ShowByUid),
                new { uid = sourceCategoryUid },
                new { uid = sourceCategoryUid });
        }

        [HttpGet("show/{uid:guid}")]
        public async Task<IActionResult> ShowByUid([FromRoute] Guid uid,
            CancellationToken cancellationToken)
        {
            var sourceCategoryDetailDTO = await _sourceCategoryService
                .GetSourceCategoryByUidAsync(uid, cancellationToken);

            return Ok(sourceCategoryDetailDTO);
        }

        [HttpGet("show-all")]
        public async Task<IActionResult> ShowAll(CancellationToken cancellationToken)
        {
            var sourceCategorySummaryDTOs = await _sourceCategoryService
                .GetAllSourceCategoriesAsync(cancellationToken);

            return Ok(sourceCategorySummaryDTOs);
        }

        [HttpGet("show-options")]
        public async Task<IActionResult> ShowOptions(CancellationToken cancellationToken)
        {
            var sourceCategoryOptionDTOs = await _sourceCategoryService
                .GetSourceCategoryOptionsAsync(cancellationToken);

            return Ok(sourceCategoryOptionDTOs);
        }

        [HttpDelete("destroy/{uid:guid}")]
        public async Task<IActionResult> Destroy([FromRoute] Guid uid,
            CancellationToken cancellationToken)
        {
            await _sourceCategoryService
                .DeleteSourceCategoryAsync(uid, cancellationToken);

            return NoContent();
        }

        [HttpPut("update/{uid:guid}")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid uid,
            [FromForm] SourceCategoryUpdateDTO sourceCategoryUpdateDTO,
            CancellationToken cancellationToken)
        {
            var sourceCategoryDetailDTO = await _sourceCategoryService
                .UpdateSourceCategoryAsync(
                uid,
                sourceCategoryUpdateDTO,
                cancellationToken);

            return Ok(sourceCategoryUpdateDTO);
        }
    }
}
