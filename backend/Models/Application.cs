using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace backend.Models;

public class Application
{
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

    [BsonElement("Resume")]
    public string? Resume { get; set; }

    [BsonElement("CoverLetter")]
    public string? CoverLetter { get; set; }

    [BsonElement("Notes")]
    public string? Notes { get; set; }
}
