using JobMarketPlace.API.DTOs;
using JobMarketPlace.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobMarketPlace.API.Controllers
{
    [ApiController]
    [Route("api/jobs")]
    public class JobsController : ControllerBase
    {
        private readonly IJobService _service;

        public JobsController(IJobService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetOpenJobs()
        {
            var jobs = await _service.GetOpenJobs();

            return Ok(jobs);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var job = await _service.GetByIdAsync(id);

            if (job == null)
                return NotFound();

            return Ok(job);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateJobDto dto)
        {
            var id = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(Get),
                new { id },
                id);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateJobDto dto)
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

        [HttpPost("{jobId:guid}/accept/{offerId:guid}")]
        public async Task<IActionResult> AcceptOffer(
            Guid jobId,
            Guid offerId)
        {
            await _service.AcceptOffer(jobId, offerId);

            return Ok();
        }
    }
}
