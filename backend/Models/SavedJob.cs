using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class SavedJob
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        [Required]
        [BsonElement("UserId")]
        public string UserId { get; set; } = null!;

        [Required]
        [BsonElement("JobOfferId")]
        public string JobOfferId { get; set; } = null!;

        [BsonElement("Notes")]
        public string? Notes { get; set; }

        [BsonElement("SavedAt")]
        public DateTime SavedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("JobOffer")]
        public JobOffer? JobOffer { get; set; }
    }
}
