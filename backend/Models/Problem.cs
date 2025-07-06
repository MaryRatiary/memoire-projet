using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace backend.Models
{
    public class Problem
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Department { get; set; }
        public string Priority { get; set; } // normal, high, urgent
        public string Status { get; set; } // pending, resolved, rejected
        public DateTime CreatedAt { get; set; }
        public string[]? Attachments { get; set; }
    }
}
