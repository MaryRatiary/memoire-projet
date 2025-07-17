using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class Problem
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public required string Id { get; set; }

        [Required]
        [BsonElement("UserId")]
        public required string UserId { get; set; }

        [Required]
        [BsonElement("Title")]
        public required string Title { get; set; }

        [Required]
        [BsonElement("Description")]
        public required string Description { get; set; }

        [Required]
        [BsonElement("Department")]
        public required string Department { get; set; }

        [Required]
        [BsonElement("Priority")]
        public required string Priority { get; set; }

        [Required]
        [BsonElement("Status")]
        public required string Status { get; set; }

        [BsonElement("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("UpdatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("ResolvedAt")]
        public DateTime? ResolvedAt { get; set; }

        [BsonElement("AssignedTo")]
        public string? AssignedTo { get; set; }

        [BsonElement("Resolution")]
        public string? Resolution { get; set; }
    }
}
