using JobMarketPlace.API.DTOs;
using JobMarketPlace.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobMarketPlace.API.Controllers
{
    [ApiController]
    [Route("api/joboffers")]
    public class JobOffersController : ControllerBase
    {
        private readonly IJobOfferService _service;

        public JobOffersController(IJobOfferService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateJobOfferDto dto)
        {
            var id = await _service.CreateAsync(dto);

            return CreatedAtAction(nameof(GetByJob), new { jobId = dto.JobId }, id);
        }

        [HttpGet("{jobId:guid}")]
        public async Task<IActionResult> GetByJob(Guid jobId)
        {
            var offers = await _service.GetByJobAsync(jobId);

            return Ok(offers);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateJobOfferDto dto)
        {
            await _service.UpdateAsync(id, dto);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);

            return NoContent();
        }
    }
}
