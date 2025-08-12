using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using System.Security.Claims;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/saved-jobs")]
    [Authorize]
    public class SavedJobsController : ControllerBase
    {
        private readonly SavedJobService _savedJobService;
        private readonly JobOfferService _jobOfferService;

        public SavedJobsController(SavedJobService savedJobService, JobOfferService jobOfferService)
        {
            _savedJobService = savedJobService;
            _jobOfferService = jobOfferService;
        }

        [HttpGet("/api/jobs/saved")]
        [HttpGet("saved")]
        public async Task<ActionResult<List<object>>> GetSavedJobs()
        {
            try
            {
                var token = Request.Cookies["auth_token"];
                if (string.IsNullOrEmpty(token)) return Unauthorized(new { message = "Token manquant" });

                var authService = HttpContext.RequestServices.GetService(typeof(AuthService)) as AuthService;
                if (authService == null) return StatusCode(500, new { message = "Service d'authentification non disponible" });

                var session = await authService._activeSessions.Find(
                    Builders<ActiveSession>.Filter.Eq(s => s.Token, token)
                ).FirstOrDefaultAsync();
                if (session == null || (session.ExpiresAt.HasValue && session.ExpiresAt < DateTime.UtcNow))
                    return Unauthorized(new { message = "Session expirée ou invalide" });

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId)) return Unauthorized(new { message = "Utilisateur non identifié" });
                var savedJobs = await _savedJobService.GetByUserIdAsync(userId);
                var allJobs = await _jobOfferService.GetAsync();
                var result = savedJobs.Select(saved => new {
                    jobId = saved.JobOfferId,
                    savedAt = saved.SavedAt,
                    notes = saved.Notes,
                    status = "saved",
                    job = allJobs.FirstOrDefault(j => j.Id == saved.JobOfferId)
                }).Where(x => x.job != null).ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la récupération des offres sauvegardées : {ex.Message}");
            }
        }

        [HttpPost("{jobId}/save")]
        public async Task<IActionResult> SaveJob(string jobId, [FromBody] object? body = null)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var already = await _savedJobService.GetByUserAndJobAsync(userId, jobId);
            if (already != null) return BadRequest("Déjà sauvegardé");

            string? notes = null;
            if (body != null)
            {
                try
                {
                    if (body is IDictionary<string, object> dict && dict.ContainsKey("notes"))
                    {
                        notes = dict["notes"]?.ToString();
                    }
                }
                catch (Exception ex)
                {
                    return BadRequest($"Erreur lors de l'analyse des notes : {ex.Message}");
                }
            }

            var savedJob = new SavedJob
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                JobOfferId = jobId,
                SavedAt = DateTime.UtcNow,
                Notes = notes
            };

            await _savedJobService.CreateAsync(savedJob);
            return Ok();
        }

        [HttpDelete("{jobId}/save")]
        public async Task<IActionResult> UnsaveJob(string jobId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            
            await _savedJobService.RemoveAsync(userId, jobId);
            return NoContent();
        }
    }
}
