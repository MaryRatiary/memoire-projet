using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using MongoDB.Driver;
using backend.Models;
using backend.DTOs;
using backend.Services;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobOffersController : ControllerBase
    {
        private readonly ILogger<JobOffersController> _logger;
        private readonly IMongoDBService _context;

        public JobOffersController(ILogger<JobOffersController> logger, IMongoDBService context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpPost]
        [Authorize(Roles = "recruiter")]
        public async Task<IActionResult> CreateJobOffer([FromBody] JobOfferDto jobOffer)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

                _logger.LogInformation("Tentative de création d'une offre d'emploi");
                _logger.LogInformation($"User ID: {userId}, Role: {userRole}");

                if (string.IsNullOrEmpty(userRole) || userRole != "recruiter")
                {
                    _logger.LogWarning($"Rôle utilisateur incorrect: {userRole}");
                    return Forbid();
                }

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized();
                }

                var jobOfferEntity = new JobOffer
                {
                    Title = jobOffer.Title,
                    Description = jobOffer.Description,
                    RecruiterId = userId,
                    CreatedAt = DateTime.UtcNow,
                    Type = jobOffer.Type,
                    Location = jobOffer.Location,
                    Company = jobOffer.Company,
                    Ministry = jobOffer.Ministry,
                    Direction = jobOffer.Direction
                };

                await _context.CreateJobOffer(jobOfferEntity);
                return CreatedAtAction(nameof(Get), new { id = jobOfferEntity.Id }, jobOfferEntity);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erreur lors de la création de l'offre: {ex.Message}");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var jobOffers = await _context.GetAsync();
            return Ok(jobOffers);
        }

        [HttpGet("{id:length(24)}")]
        public async Task<IActionResult> Get(string id)
        {
            var jobOffer = await _context.GetAsync(id);
            if (jobOffer == null)
                return NotFound();

            // Incrémenter le compteur de vues
            await _context.IncrementViewsAsync(id);
            return Ok(jobOffer);
        }

        [HttpGet("ministries")]
        public async Task<IActionResult> GetMinistries()
        {
            var jobOffers = await _context.GetAsync();
            var ministries = jobOffers.Select(j => j.Ministry).Distinct().Where(m => !string.IsNullOrEmpty(m)).ToList();
            return Ok(ministries);
        }

        [HttpGet("saved")]
        [Authorize]
        public async Task<IActionResult> GetSavedJobs([FromServices] AuthService authService)
        {
            var token = Request.Cookies["auth_token"];
            if (string.IsNullOrEmpty(token)) return Unauthorized();
            var session = await authService._activeSessions.Find(
                Builders<ActiveSession>.Filter.Eq(s => s.Token, token)
            ).FirstOrDefaultAsync();
            if (session == null || (session.ExpiresAt.HasValue && session.ExpiresAt < DateTime.UtcNow))
                return Unauthorized(new { message = "Session expirée ou invalide" });
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var savedJobs = await _context.GetSavedJobsForUser(userId);
            return Ok(savedJobs);
        }

        [HttpGet("locations")]
        public async Task<IActionResult> GetLocations()
        {
            var jobOffers = await _context.GetAsync();
            var locations = jobOffers.Select(j => j.Location).Distinct().Where(l => !string.IsNullOrEmpty(l)).ToList();
            return Ok(locations);
        }

        [HttpGet("recruiter/{recruiterId}")]
        public async Task<IActionResult> GetByRecruiter(string recruiterId)
        {
            var jobOffers = await _context.GetByRecruiterAsync(recruiterId);
            return Ok(jobOffers);
        }

        [Authorize(Roles = "recruiter")]
        [HttpPut("{id:length(24)}")]
        public async Task<IActionResult> Update(string id, [FromBody] JobOffer updatedJobOffer)
        {
            var existingJobOffer = await _context.GetAsync(id);
            if (existingJobOffer == null)
                return NotFound();

            var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
            if (string.IsNullOrEmpty(userId) || existingJobOffer.RecruiterId != userId)
                return Unauthorized();

            updatedJobOffer.Id = id;
            updatedJobOffer.RecruiterId = userId;

            var success = await _context.UpdateAsync(id, updatedJobOffer);
            if (!success)
                return StatusCode(500, "Une erreur s'est produite lors de la mise à jour de l'offre d'emploi");

            return NoContent();
        }

        [Authorize(Roles = "recruiter")]
        [HttpDelete("{id:length(24)}")]
        public async Task<IActionResult> Delete(string id)
        {
            var jobOffer = await _context.GetAsync(id);
            if (jobOffer == null)
                return NotFound();

            var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
            if (string.IsNullOrEmpty(userId) || jobOffer.RecruiterId != userId)
                return Unauthorized();

            var success = await _context.DeleteAsync(id);
            if (!success)
                return StatusCode(500, "Une erreur s'est produite lors de la suppression de l'offre d'emploi");

            return NoContent();
        }

        [HttpGet("{id:length(24)}/stats")]
        public async Task<IActionResult> GetJobStats(string id)
        {
            var stats = await _context.GetJobStatsAsync(id);
            return Ok(stats);
        }

        [HttpGet("{id:length(24)}/applications")]
        public async Task<IActionResult> GetJobApplications(string id)
        {
            var jobOffer = await _context.GetAsync(id);
            if (jobOffer == null)
                return NotFound();

            // Vérifier si l'utilisateur est le recruteur de cette offre
            var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
            if (string.IsNullOrEmpty(userId) || jobOffer.RecruiterId != userId)
                return Unauthorized();

            var applications = await _context.GetJobApplicationsAsync(id);
            return Ok(applications);
        }

        [Authorize]
        [HttpPost("{id:length(24)}/apply")]
        public async Task<IActionResult> ApplyToJob(string id, [FromBody] Application application, [FromServices] AuthService authService)
        {
            var token = Request.Cookies["auth_token"];
            if (string.IsNullOrEmpty(token)) return Unauthorized();
            var session = await authService._activeSessions.Find(
                Builders<ActiveSession>.Filter.Eq(s => s.Token, token)
            ).FirstOrDefaultAsync();
            if (session == null || (session.ExpiresAt.HasValue && session.ExpiresAt < DateTime.UtcNow))
                return Unauthorized(new { message = "Session expirée ou invalide" });
            var jobOffer = await _context.GetAsync(id);
            if (jobOffer == null)
                return NotFound();

            var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            // Vérifier si l'utilisateur n'a pas déjà postulé
            if (jobOffer.Applications?.Any(a => a.UserId == userId) == true)
                return BadRequest("Vous avez déjà postulé à cette offre");

            application.UserId = userId;
            application.AppliedAt = DateTime.UtcNow;

            var success = await _context.AddApplicationAsync(id, application);
            if (!success)
                return StatusCode(500, "Une erreur s'est produite lors de l'envoi de la candidature");

            return Ok("Candidature envoyée avec succès");
        }
    }
}
