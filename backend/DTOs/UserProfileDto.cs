using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public class UserProfileDto
{
    [Required]
    public required string Id { get; set; }
    
    [Required]
    public required string FirstName { get; set; }
    
    [Required]
    public required string LastName { get; set; }
    
    [Required]
    public required string Email { get; set; }
    
    [Required]
    public required string Role { get; set; }

    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? ProfilePicture { get; set; }
}
