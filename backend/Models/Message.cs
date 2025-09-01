using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;
using System;

namespace backend.Models
{
    public class Message
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        [Required]
        [BsonElement("SenderId")]
        public string SenderId { get; set; } = null!;

        [Required]
        [BsonElement("RecipientId")]
        public string RecipientId { get; set; } = null!;

        [BsonElement("Content")]
        public string? Content { get; set; }

        [BsonElement("SentAt")]
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        [BsonElement("IsRead")]
        public bool IsRead { get; set; } = false;

        // For reply functionality
        [BsonRepresentation(BsonType.ObjectId)]
        public string? ParentMessageId { get; set; }

        // Attachment fields
        [BsonElement("AttachmentUrl")]
        public string? AttachmentUrl { get; set; }

        [BsonElement("AttachmentType")]
        public string? AttachmentType { get; set; } // e.g., "image", "pdf", "doc"
    }
}
