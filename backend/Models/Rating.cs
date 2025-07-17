using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class Rating
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public required string Id { get; set; }

        [Required]
        [BsonElement("ToId")]
        public required string ToId { get; set; }

        [Required]
        [BsonElement("FromId")]
        public required string FromId { get; set; }

        [BsonElement("Score")]
        [Range(1, 5)]
        public int Score { get; set; }

        [Required]
        [BsonElement("Type")]
        public required string Type { get; set; }

        [BsonElement("Comment")]
        public string? Comment { get; set; }

        [BsonElement("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
