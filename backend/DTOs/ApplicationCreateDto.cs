using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public class ApplicationCreateDto
{
    public string? CandidateName { get; set; }
    
    [Required]
    public string JobOfferId { get; set; } = null!;
    
    public string? Resume { get; set; }
    
    public string? CoverLetter { get; set; }
    
    public string? Notes { get; set; }
}
