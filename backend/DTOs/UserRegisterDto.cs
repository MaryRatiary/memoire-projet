using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public class UserRegisterDto
{
    [Required]
    public required string FirstName { get; set; }

    [Required]
    public required string LastName { get; set; }

    [Required]
    [EmailAddress]
    public required string Email { get; set; }

    [Required]
    [MinLength(6)]
    public required string Password { get; set; }

    [Required]
    public required string Role { get; set; }

    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
}
