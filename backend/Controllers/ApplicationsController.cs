using backend.Models;
using backend.Services;
using backend.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class ApplicationsController : ControllerBase
    {
        private readonly ApplicationService _applicationService;
        private readonly JobOfferService _jobOfferService;
        private readonly ILogger<ApplicationsController> _logger;

        public ApplicationsController(ApplicationService applicationService, JobOfferService jobOfferService, ILogger<ApplicationsController> logger)
        {
            _applicationService = applicationService;
            _jobOfferService = jobOfferService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<List<Application>>> Get() =>
            await _applicationService.GetAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Application>> Get(string id)
        {
            var application = await _applicationService.GetAsync(id);
            if (application is null)
                return NotFound();
            return application;
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<Application>>> GetByUserId(string userId) =>
            await _applicationService.GetByUserIdAsync(userId);

        [HttpGet("job/{jobOfferId}")]
        public async Task<ActionResult<List<Application>>> GetByJobOfferId(string jobOfferId) =>
            await _applicationService.GetByJobOfferIdAsync(jobOfferId);

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ApplicationCreateDto dto)
        {
            if (string.IsNullOrEmpty(dto.JobOfferId))
            {
                return BadRequest("jobOfferId is required");
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { error = "User not authenticated" });
            }

            var newApplication = new Application
            {
                Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString(),
                UserId = userId,
                JobOfferId = dto.JobOfferId,
                Status = "pending",
                AppliedAt = DateTime.UtcNow,
                // Optionally map other fields from dto if needed
            };

            await _applicationService.CreateAsync(newApplication);
            return CreatedAtAction(nameof(Get), new { id = newApplication.Id }, newApplication);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, Application updatedApplication)
        {
            var application = await _applicationService.GetAsync(id);
            if (application is null)
            {
                return NotFound(new { error = "Application not found" });
            }

            updatedApplication.Id = application.Id;
            await _applicationService.UpdateAsync(id, updatedApplication);
            return NoContent();
        }

        [HttpPut("{applicationId}/status")]
        public async Task<IActionResult> UpdateStatus(string applicationId, [FromBody] dynamic body)
        {
            if (body?.status == null)
            {
                return BadRequest(new { error = "Status is required" });
            }

            var application = await _applicationService.GetAsync(applicationId);
            if (application is null)
            {
                return NotFound(new { error = "Application not found" });
            }

            application.Status = (string)body.status;
            await _applicationService.UpdateAsync(applicationId, application);
            return Ok(application);
        }

        [HttpGet("status")]
        public async Task<ActionResult<List<object>>> GetMyStatus()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { error = "User not authenticated" });
            }

            var applications = await _applicationService.GetByUserIdAsync(userId);
            var result = new List<object>();
            foreach (var app in applications)
            {
                var job = await _jobOfferService.GetAsync(app.JobOfferId);
                result.Add(new {
                    id = app.Id,
                    status = app.Status,
                    createdAt = app.AppliedAt,
                    updatedAt = app.UpdatedAt,
                    job = job == null ? null : new {
                        title = job.Title,
                        company = job.Company
                    }
                });
            }
            return result;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var application = await _applicationService.GetAsync(id);
            if (application is null)
                return NotFound();
            await _applicationService.RemoveAsync(id);
            return NoContent();
        }

        [HttpGet("me")]
        public async Task<ActionResult<List<Application>>> GetMyApplications()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var applications = await _applicationService.GetByUserIdAsync(userId);
            return applications;
        }
    }
}
