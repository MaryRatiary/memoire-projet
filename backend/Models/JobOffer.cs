using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace backend.Models;

public class JobOffer
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonElement("RecruiterId")]
    [Required]
    public string RecruiterId { get; set; } = null!;

    [BsonElement("Title")]
    [Required]
    public string Title { get; set; } = null!;

    [BsonElement("Description")]
    [Required]
    public string Description { get; set; } = null!;

    [BsonElement("Company")]
    [Required]
    public string Company { get; set; } = null!;

    [BsonElement("Location")]
    [Required]
    public string Location { get; set; } = null!;

    [BsonElement("Ministry")]
    [Required]
    public string Ministry { get; set; } = null!;

    [BsonElement("Direction")]
    [Required]
    public string Direction { get; set; } = null!;

    [BsonElement("Type")]
    [Required]
    public string Type { get; set; } = "CDI";

    [BsonElement("Views")]
    public int Views { get; set; }

    [BsonElement("Tags")]
    public List<string> Tags { get; set; } = new();

    [BsonElement("SavedBy")]
    public List<string> SavedBy { get; set; } = new();

    [BsonElement("Applications")]
    public List<Application> Applications { get; set; } = new();

    [BsonElement("CreatedAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("UpdatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("IsActive")]
    public bool IsActive { get; set; } = true;
}
