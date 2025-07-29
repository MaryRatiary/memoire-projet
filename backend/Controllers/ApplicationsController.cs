using backend.Models;
using backend.Services;
using backend.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using MongoDB.Driver;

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

        // Endpoint pour récupérer les candidatures par offre d'emploi
        [HttpGet("job/{jobId}")]
        [Authorize(Roles = "recruiter")]
        public async Task<IActionResult> GetApplicationsByJobId(string jobId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            // Vérifier si l'offre d'emploi appartient au recruteur
            var jobOffer = await _jobOfferService.GetAsync(jobId);
            if (jobOffer == null || jobOffer.RecruiterId != userId)
                return Forbid();

            var applications = await _applicationService.GetByJobOfferIdAsync(jobId);
            return Ok(applications);
        }

        // Endpoint pour mettre à jour le statut d'une candidature
        [HttpPut("{id}/status")]
        [Authorize(Roles = "recruiter")]
        public async Task<IActionResult> UpdateApplicationStatus(string id, [FromBody] string status)
        {
            try 
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                // Get the application
                var application = await _applicationService.GetAsync(id);
                if (application == null)
                    return NotFound();

                // Get the job offer to verify ownership
                var jobOffer = await _jobOfferService.GetAsync(application.JobOfferId);
                if (jobOffer == null || jobOffer.RecruiterId != userId)
                    return Forbid();

                // Update the status
                await _applicationService.UpdateStatusAsync(id, status);
                
                return Ok(new { message = "Status updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating application status");
                return StatusCode(500, new { message = "An error occurred while updating the status" });
            }
        }

        // Endpoint pour récupérer le statut des candidatures de l'utilisateur connecté
        [HttpGet("status")]
        [Authorize]
        public async Task<IActionResult> GetApplicationStatus([FromServices] AuthService authService)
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
            var applications = await _applicationService.GetByUserIdAsync(userId);
            var result = new List<object>();
            foreach (var app in applications)
            {
                var job = await _jobOfferService.GetAsync(app.JobOfferId);
                result.Add(new {
                    id = app.Id,
                    jobOfferId = app.JobOfferId,
                    status = app.Status,
                    appliedAt = app.AppliedAt.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                    updatedAt = app.UpdatedAt.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                    job = new {
                        title = job?.Title ?? "",
                        company = job?.Company ?? ""
                    }
                });
            }
            return Ok(result);
        }

        // Endpoint pour créer une nouvelle candidature
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> PostApplication([FromBody] ApplicationCreateDto dto)
        {
            _logger.LogInformation("Début de création d'une nouvelle candidature");
            
            if (dto == null)
            {
                _logger.LogWarning("Tentative de création d'une candidature avec un DTO null");
                return BadRequest("Les données de candidature sont requises");
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogWarning("Tentative de création d'une candidature sans utilisateur authentifié");
                return Unauthorized("Utilisateur non authentifié");
            }

            // Vérifier si l'offre existe
            var jobOffer = await _jobOfferService.GetAsync(dto.JobOfferId);
            if (jobOffer == null)
            {
                _logger.LogWarning($"Tentative de candidature pour une offre inexistante: {dto.JobOfferId}");
                return NotFound("Offre d'emploi non trouvée");
            }

            var application = new Application
            {
                JobOfferId = dto.JobOfferId,
                UserId = userId,  // Ajout de l'ID de l'utilisateur
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                Education = dto.Education,
                Experience = dto.Experience,
                Skills = dto.Skills,
                Languages = dto.Languages,
                Linkedin = dto.Linkedin,
                Portfolio = dto.Portfolio,
                Motivation = dto.Motivation,
                References = dto.References,
                Resume = dto.Resume,
                CoverLetter = dto.CoverLetter,
                Notes = dto.Notes,
                Status = "pending",  // Ajout du statut initial
                AppliedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await _applicationService.CreateAsync(application);
            return Ok(application);
        }

        // Endpoint pour le recruteur : voir toutes les infos des candidats pour une offre donnée
        [HttpGet("job/{jobOfferId}/full")]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "recruiter")]
        public async Task<ActionResult<List<object>>> GetFullApplicationsByJob(string jobOfferId)
        {
            // Vérifier que le user est bien le propriétaire de l'offre
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var job = await _jobOfferService.GetAsync(jobOfferId);
            if (job == null)
                return NotFound(new { error = "Offre non trouvée" });
            if (job.RecruiterId != userId)
                return Forbid();

            var applications = await _applicationService.GetByJobOfferIdAsync(jobOfferId);
            var result = applications.Select(app => new {
                id = app.Id,
                userId = app.UserId,
                firstName = app.FirstName,
                lastName = app.LastName,
                email = app.Email,
                phone = app.Phone,
                address = app.Address,
                education = app.Education,
                experience = app.Experience,
                skills = app.Skills,
                languages = app.Languages,
                linkedin = app.Linkedin,
                portfolio = app.Portfolio,
                motivation = app.Motivation,
                resume = app.Resume,
                coverLetter = app.CoverLetter,
                references = app.References,
                status = app.Status,
                appliedAt = app.AppliedAt.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                updatedAt = app.UpdatedAt.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
            }).ToList();
            return Ok(result);
        }
    }
}
