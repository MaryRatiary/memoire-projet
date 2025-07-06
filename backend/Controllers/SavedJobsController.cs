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
                
                var result = savedJobs.Select(saved => {
                    var job = allJobs.FirstOrDefault(j => j.Id == saved.JobOfferId);
                    return new {
                        jobId = saved.JobOfferId,
                        savedAt = saved.SavedAt,
                        notes = saved.Notes,
                        status = "saved",
                        job = job
                    };
                }).Where(x => x.job != null).ToList();
                
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la récupération des offres sauvegardées : {ex.Message}");
            }
        }

        [HttpPost("{jobId}/save")]
        public async Task<IActionResult> SaveJob(string jobId, [FromBody] object body = null)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            var already = await _savedJobService.GetByUserAndJobAsync(userId, jobId);
            if (already != null) return BadRequest("Déjà sauvegardé");
            string notes = null;
            if (body != null)
            {
                try
                {
                    var dict = body as IDictionary<string, object>;
                    if (dict != null && dict.ContainsKey("notes") && dict["notes"] != null)
                        notes = dict["notes"].ToString();
                    else if (body.GetType().GetProperty("notes") != null)
                        notes = body.GetType().GetProperty("notes")?.GetValue(body)?.ToString();
                }
                catch { /* ignore parsing errors, notes stays null */ }
            }
            var savedJob = new SavedJob { UserId = userId, JobOfferId = jobId, Notes = notes };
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
