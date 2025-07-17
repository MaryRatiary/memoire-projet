using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public class ApplicationCreateDto
{
    [Required]
    public string JobOfferId { get; set; } = null!;

    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    
    public string? Resume { get; set; }
    
    public string? CoverLetter { get; set; }
    
    public string? Notes { get; set; }
}
