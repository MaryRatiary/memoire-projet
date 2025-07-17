using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class Notification
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public required string Id { get; set; }

        [Required]
        [BsonElement("UserId")]
        public required string UserId { get; set; }

        [Required]
        [BsonElement("Content")]
        public required string Content { get; set; }

        [BsonElement("Type")]
        public string? Type { get; set; }

        [BsonElement("RelatedId")]
        public string? RelatedId { get; set; }

        [BsonElement("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("ReadAt")]
        public DateTime? ReadAt { get; set; }

        [BsonElement("IsRead")]
        public bool IsRead { get; set; }
    }
}
