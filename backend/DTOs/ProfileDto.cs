namespace backend.DTOs;

public class ProfileDto
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public string? CoverPhotoUrl { get; set; }
    public List<ActivityDto> Activities { get; set; } = new();
}

public class ActivityDto
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // e.g. "post", "comment", "job_application", etc.
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
