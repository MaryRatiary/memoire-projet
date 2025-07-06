using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace backend.Models
{
    public class Application
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string UserId { get; set; }
        public string JobOfferId { get; set; }
        public string Status { get; set; } // pending, accepted, rejected
        public DateTime AppliedAt { get; set; }
        public string? CvUrl { get; set; }
        public string? CoverLetterUrl { get; set; }
        public string? Notes { get; set; }
    }
}
