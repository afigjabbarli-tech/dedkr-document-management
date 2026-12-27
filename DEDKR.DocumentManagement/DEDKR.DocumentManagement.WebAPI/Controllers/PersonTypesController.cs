using DEDKR.DocumentManagement.WebAPI.Services.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/person-types")]
    public class PersonTypesController : ControllerBase
    {
        private readonly IPersonTypeService _personTypeService;

        public PersonTypesController(
            IPersonTypeService personTypeService)
        {
            _personTypeService = personTypeService;
        }

        [HttpGet("show-options")]
        public async Task<IActionResult> GetPersonTypeOptions(
            CancellationToken cancellationToken = default)
        {
            var result = await _personTypeService
                .GetPersonTypeOptionsAsync(cancellationToken);

            return Ok(result);
        }
    }
}
