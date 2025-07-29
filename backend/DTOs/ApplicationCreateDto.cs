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
    public string Address { get; set; } = string.Empty;
    public string Education { get; set; } = string.Empty;
    public string Experience { get; set; } = string.Empty;
    public string Skills { get; set; } = string.Empty;
    public string Languages { get; set; } = string.Empty;
    public string Linkedin { get; set; } = string.Empty;
    public string Portfolio { get; set; } = string.Empty;
    public string Motivation { get; set; } = string.Empty;
    public string? References { get; set; }
    public string? Resume { get; set; }
    public string? CoverLetter { get; set; }
    public string? Notes { get; set; }
}
