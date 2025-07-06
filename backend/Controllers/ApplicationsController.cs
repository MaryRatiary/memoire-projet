using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class ApplicationsController : ControllerBase
    {
        private readonly ApplicationService _applicationService;

        public ApplicationsController(ApplicationService applicationService)
        {
            _applicationService = applicationService;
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
        public async Task<IActionResult> Post([FromBody] dynamic body)
        {
            // Permet de postuler rapidement avec juste un jobOfferId
            if (body != null && body.jobOfferId != null)
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();
                var newApplication = new Application
                {
                    UserId = userId,
                    JobOfferId = (string)body.jobOfferId,
                    Status = "pending",
                    AppliedAt = DateTime.UtcNow
                };
                await _applicationService.CreateAsync(newApplication);
                return CreatedAtAction(nameof(Get), new { id = newApplication.Id }, newApplication);
            }
            // ...fallback: ancienne logique si besoin...
            return BadRequest("Invalid request body");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, Application updatedApplication)
        {
            var application = await _applicationService.GetAsync(id);
            if (application is null)
                return NotFound();
            updatedApplication.Id = application.Id;
            await _applicationService.UpdateAsync(id, updatedApplication);
            return NoContent();
        }

        // Mettre à jour le statut d'une candidature
        [HttpPut("{applicationId}/status")]
        public async Task<IActionResult> UpdateStatus(string applicationId, [FromBody] dynamic body)
        {
            var application = await _applicationService.GetAsync(applicationId);
            if (application is null)
                return NotFound();
            if (body == null || body.status == null)
                return BadRequest("Missing status");
            application.Status = (string)body.status;
            await _applicationService.UpdateAsync(applicationId, application);
            return Ok(application);
        }

        // Récupérer les candidatures de l'utilisateur connecté (pour /applications/status)
        [HttpGet("status")]
        public async Task<ActionResult<List<Application>>> GetMyStatus()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var applications = await _applicationService.GetByUserIdAsync(userId);
            return applications;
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
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var applications = await _applicationService.GetByUserIdAsync(userId);
            return applications;
        }
    }
}
