using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public class JobOfferCreateDto
{
    [Required]
    public required string Title { get; set; }

    [Required]
    public required string Description { get; set; }

    [Required]
    public required string Type { get; set; } = "CDI";

    [Required]
    public required string Location { get; set; }

    [Required]
    public required string Company { get; set; }

    [Required]
    public required string Ministry { get; set; }

    [Required]
    public required string Direction { get; set; }

    public List<string>? Tags { get; set; }

    public string? RecruiterId { get; set; }
}
