using JobMarketPlace.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobMarketPlace.API.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _service;

        public CustomersController(ICustomerService service)
        {
            _service = service;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var customer = await _service.GetAsync(id);

            if (customer == null)
                return NotFound();

            return Ok(customer);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string lastname)
        {
            var customers = await _service.SearchAsync(lastname);

            return Ok(customers);
        }
    }
}
