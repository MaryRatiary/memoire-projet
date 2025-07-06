using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace backend.Models
{
    public class Rating
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string ToId { get; set; } // User or JobOffer
        public string FromId { get; set; }
        public int Score { get; set; }
        public string? Comment { get; set; }
        public string Type { get; set; } // user, job
        public DateTime CreatedAt { get; set; }
    }
}
