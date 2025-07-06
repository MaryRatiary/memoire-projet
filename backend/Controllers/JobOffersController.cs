using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobOffersController : ControllerBase
    {
        private readonly JobOfferService _jobOfferService;

        public JobOffersController(JobOfferService jobOfferService)
        {
            _jobOfferService = jobOfferService;
        }

        [HttpGet]
        public async Task<ActionResult<List<JobOffer>>> Get() =>
            await _jobOfferService.GetAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<JobOffer>> Get(string id)
        {
            var jobOffer = await _jobOfferService.GetAsync(id);
            if (jobOffer is null)
                return NotFound();
            return jobOffer;
        }

        [HttpPost]
        public async Task<IActionResult> Post(JobOffer newJobOffer)
        {
            await _jobOfferService.CreateAsync(newJobOffer);
            return CreatedAtAction(nameof(Get), new { id = newJobOffer.Id }, newJobOffer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, JobOffer updatedJobOffer)
        {
            var jobOffer = await _jobOfferService.GetAsync(id);
            if (jobOffer is null)
                return NotFound();
            updatedJobOffer.Id = jobOffer.Id;
            await _jobOfferService.UpdateAsync(id, updatedJobOffer);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var jobOffer = await _jobOfferService.GetAsync(id);
            if (jobOffer is null)
                return NotFound();
            await _jobOfferService.RemoveAsync(id);
            return NoContent();
        }
    }

    [ApiController]
    [Route("api/jobs")]
    public class JobsController : ControllerBase
    {
        private readonly JobOfferService _jobOfferService;

        public JobsController(JobOfferService jobOfferService)
        {
            _jobOfferService = jobOfferService;
        }

        [HttpGet]
        public async Task<ActionResult<List<JobOffer>>> Get() =>
            await _jobOfferService.GetAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<JobOffer>> Get(string id)
        {
            var jobOffer = await _jobOfferService.GetAsync(id);
            if (jobOffer is null)
                return NotFound();
            return jobOffer;
        }

        [HttpPost]
        public async Task<IActionResult> Post(JobOffer newJobOffer)
        {
            await _jobOfferService.CreateAsync(newJobOffer);
            return CreatedAtAction(nameof(Get), new { id = newJobOffer.Id }, newJobOffer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, JobOffer updatedJobOffer)
        {
            var jobOffer = await _jobOfferService.GetAsync(id);
            if (jobOffer is null)
                return NotFound();
            updatedJobOffer.Id = jobOffer.Id;
            await _jobOfferService.UpdateAsync(id, updatedJobOffer);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var jobOffer = await _jobOfferService.GetAsync(id);
            if (jobOffer is null)
                return NotFound();
            await _jobOfferService.RemoveAsync(id);
            return NoContent();
        }
    }
}
