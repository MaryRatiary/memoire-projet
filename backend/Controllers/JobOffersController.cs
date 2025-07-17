using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;
using backend.DTOs;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobOffersController : ControllerBase
{
    private readonly JobOfferService _jobOfferService;
    private readonly ILogger<JobOffersController> _logger;

    public JobOffersController(JobOfferService jobOfferService, ILogger<JobOffersController> logger)
    {
        _jobOfferService = jobOfferService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var jobOffers = await _jobOfferService.GetAsync();
        return Ok(jobOffers);
    }

    [HttpGet("{id:length(24)}")]
    public async Task<IActionResult> Get(string id)
    {
        var jobOffer = await _jobOfferService.GetAsync(id);
        if (jobOffer == null)
            return NotFound();

        // Incrémenter le compteur de vues
        await _jobOfferService.IncrementViewsAsync(id);
        return Ok(jobOffer);
    }

    [Authorize(Roles = "recruiter")]
    [HttpGet("ministries")]
    public async Task<IActionResult> GetMinistries()
    {
        var jobOffers = await _jobOfferService.GetAsync();
        var ministries = jobOffers.Select(j => j.Ministry).Distinct().Where(m => !string.IsNullOrEmpty(m)).ToList();
        return Ok(ministries);
    }

    [HttpGet("locations")]
    public async Task<IActionResult> GetLocations()
    {
        var jobOffers = await _jobOfferService.GetAsync();
        var locations = jobOffers.Select(j => j.Location).Distinct().Where(l => !string.IsNullOrEmpty(l)).ToList();
        return Ok(locations);
    }

    [HttpGet("recruiter/{recruiterId}")]
    public async Task<IActionResult> GetByRecruiter(string recruiterId)
    {
        var jobOffers = await _jobOfferService.GetByRecruiterAsync(recruiterId);
        return Ok(jobOffers);
    }

    [Authorize(Roles = "recruiter")]
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] JobOfferCreateDto jobOfferDto)
    {
        _logger.LogInformation("Tentative de création d'une offre d'emploi");
        
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Modèle invalide: {Errors}", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return BadRequest(ModelState);
        }

        var userId = User.FindFirst("id")?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            _logger.LogWarning("ID utilisateur non trouvé dans les claims");
            return Unauthorized(new { error = "Utilisateur non authentifié" });
        }

        var userRole = User.FindFirst("role")?.Value;
        if (userRole != "recruiter")
        {
            _logger.LogWarning("Rôle utilisateur incorrect: {Role}", userRole);
            return Forbid();
        }

        var jobOffer = new JobOffer
        {
            Title = jobOfferDto.Title,
            Description = jobOfferDto.Description,
            Type = jobOfferDto.Type,
            Location = jobOfferDto.Location,
            Company = jobOfferDto.Company,
            Ministry = jobOfferDto.Ministry,
            Direction = jobOfferDto.Direction,
            Tags = jobOfferDto.Tags ?? new List<string>(),
            RecruiterId = userId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Views = 0,
            Applications = new List<Application>()
        };

        try
        {
            var result = await _jobOfferService.CreateAsync(jobOffer);
            if (result == null)
            {
                _logger.LogError("Échec de la création de l'offre d'emploi - résultat null");
                return StatusCode(500, new { error = "Une erreur s'est produite lors de la création de l'offre d'emploi" });
            }

            _logger.LogInformation("Offre d'emploi créée avec succès. ID: {JobId}", result.Id);
            return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la création d'une offre d'emploi");
            return StatusCode(500, new { error = "Une erreur s'est produite lors de la création de l'offre d'emploi" });
        }
    }

    [Authorize(Roles = "recruiter")]
    [HttpPut("{id:length(24)}")]
    public async Task<IActionResult> Update(string id, [FromBody] JobOffer updatedJobOffer)
    {
        var existingJobOffer = await _jobOfferService.GetAsync(id);
        if (existingJobOffer == null)
            return NotFound();

        var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
        if (string.IsNullOrEmpty(userId) || existingJobOffer.RecruiterId != userId)
            return Unauthorized();

        updatedJobOffer.Id = id;
        updatedJobOffer.RecruiterId = userId;

        var success = await _jobOfferService.UpdateAsync(id, updatedJobOffer);
        if (!success)
            return StatusCode(500, "Une erreur s'est produite lors de la mise à jour de l'offre d'emploi");

        return NoContent();
    }

    [Authorize(Roles = "recruiter")]
    [HttpDelete("{id:length(24)}")]
    public async Task<IActionResult> Delete(string id)
    {
        var jobOffer = await _jobOfferService.GetAsync(id);
        if (jobOffer == null)
            return NotFound();

        var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
        if (string.IsNullOrEmpty(userId) || jobOffer.RecruiterId != userId)
            return Unauthorized();

        var success = await _jobOfferService.DeleteAsync(id);
        if (!success)
            return StatusCode(500, "Une erreur s'est produite lors de la suppression de l'offre d'emploi");

        return NoContent();
    }

    [HttpGet("{id:length(24)}/stats")]
    public async Task<IActionResult> GetJobStats(string id)
    {
        var stats = await _jobOfferService.GetJobStatsAsync(id);
        return Ok(stats);
    }

    [HttpGet("{id:length(24)}/applications")]
    public async Task<IActionResult> GetJobApplications(string id)
    {
        var jobOffer = await _jobOfferService.GetAsync(id);
        if (jobOffer == null)
            return NotFound();

        // Vérifier si l'utilisateur est le recruteur de cette offre
        var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
        if (string.IsNullOrEmpty(userId) || jobOffer.RecruiterId != userId)
            return Unauthorized();

        var applications = await _jobOfferService.GetJobApplicationsAsync(id);
        return Ok(applications);
    }

    [Authorize]
    [HttpPost("{id:length(24)}/apply")]
    public async Task<IActionResult> ApplyToJob(string id, [FromBody] Application application)
    {
        var jobOffer = await _jobOfferService.GetAsync(id);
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

        var success = await _jobOfferService.AddApplicationAsync(id, application);
        if (!success)
            return StatusCode(500, "Une erreur s'est produite lors de l'envoi de la candidature");

        return Ok("Candidature envoyée avec succès");
    }
}
