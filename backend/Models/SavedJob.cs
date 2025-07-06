using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace backend.Models
{
    public class SavedJob
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        [BsonRequired]
        public string UserId { get; set; }
        [BsonRequired]
        public string JobOfferId { get; set; }
        public string? Notes { get; set; }
        public DateTime SavedAt { get; set; } = DateTime.UtcNow;
    }
}
