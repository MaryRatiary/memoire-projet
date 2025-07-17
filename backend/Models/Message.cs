using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class Message
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public required string Id { get; set; }

        [Required]
        [BsonElement("SenderId")]
        public required string SenderId { get; set; }

        [Required]
        [BsonElement("ReceiverId")]
        public required string ReceiverId { get; set; }

        [Required]
        [BsonElement("Content")]
        public required string Content { get; set; }

        [BsonElement("SentAt")]
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        [BsonElement("ReadAt")]
        public DateTime? ReadAt { get; set; }
    }
}
