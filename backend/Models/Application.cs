using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace backend.Models;

public class Application
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Education { get; set; } = string.Empty;
    public string Experience { get; set; } = string.Empty;
    public string Skills { get; set; } = string.Empty;
    public string Languages { get; set; } = string.Empty;
    public string Linkedin { get; set; } = string.Empty;
    public string Portfolio { get; set; } = string.Empty;
    public string Motivation { get; set; } = string.Empty;
    public string? References { get; set; }
    public string? Resume { get; set; } // Chemin ou base64 du CV
    public string? CoverLetter { get; set; } // Chemin ou base64 de la lettre de motivation
    public string? Notes { get; set; } // Notes internes du recruteur
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonElement("UserId")]
    public string UserId { get; set; } = null!;

    [BsonElement("JobOfferId")]
    public string JobOfferId { get; set; } = null!;

    [BsonElement("CandidateName")]
    public string CandidateName { get; set; } = string.Empty;

    [BsonElement("JobTitle")]
    public string JobTitle { get; set; } = string.Empty;

    [BsonElement("Status")]
    public string Status { get; set; } = "en_attente";

    [BsonElement("AppliedAt")]
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("UpdatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // ...existing code...
}
