using JobMarketPlace.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobMarketPlace.API.Controllers
{
    [ApiController]
    [Route("api/contractors")]
    public class ContractorsController : ControllerBase
    {
        private readonly IContractorService _service;

        public ContractorsController(IContractorService service)
        {
            _service = service;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var contractor = await _service.GetAsync(id);

            if (contractor == null)
                return NotFound();

            return Ok(contractor);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string name)
        {
            var contractors = await _service.SearchAsync(name);

            return Ok(contractors);
        }
    }
}
