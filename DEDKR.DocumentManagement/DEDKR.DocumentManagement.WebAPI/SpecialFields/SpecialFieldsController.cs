using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DEDKR.DocumentManagement.WebAPI.SpecialFields;

[ApiController, Route("api/v1/special-fields"), FormException]
public sealed class SpecialFieldsController(ISpecialFieldService service) : ControllerBase
{
    [HttpGet("document-types/{type:long:min(1)}/fields")]
    public async Task<IActionResult> Schema(long type, CancellationToken ct) =>
        Ok(await service.GetForm(type, ct));

    [HttpGet("documents/{id:long:min(1)}")]
    public async Task<IActionResult> Read(long id, [FromQuery] int? revision, CancellationToken ct)
    {
        if (revision <= 0) return BadRequest();
        return Ok(await service.Read(id, revision, ct));
    }

    [HttpPost("documents/store"), RequestSizeLimit(2_097_152)]
    public async Task<IActionResult> Create([FromBody] NewDocument dto, CancellationToken ct)
    {
        long id = await service.Create(dto, ct);
        return CreatedAtAction(nameof(Read), new { id }, new { document_id = id, revision = 1 });
    }

    [HttpPut("documents/{id:long:min(1)}/fields"), RequestSizeLimit(2_097_152)]
    public async Task<IActionResult> Replace(long id, [FromBody] Edit dto, CancellationToken ct) =>
        Ok(new { revision = await service.Replace(id, dto, ct) });
}

public sealed class FormExceptionAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        if (context.Exception is not FormError error) return;
        context.Result = new ObjectResult(new ValidationProblemDetails(
            new Dictionary<string, string[]> { [error.Key] = [error.Message] })
        { Status = error.Status })
        { StatusCode = error.Status };
        context.ExceptionHandled = true;
    }
}
