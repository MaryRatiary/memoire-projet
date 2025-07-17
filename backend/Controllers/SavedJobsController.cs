using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId)) return Unauthorized();
                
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
                    else
                    {
                        var notesProperty = body.GetType().GetProperty("notes");
                        if (notesProperty != null)
                        {
                            notes = notesProperty.GetValue(body)?.ToString();
                        }
                    }
                }
                catch 
                { 
                    // Ignore parsing errors, notes stays null
                }
            }

            var savedJob = new SavedJob 
            { 
                UserId = userId, 
                JobOfferId = jobId, 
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
