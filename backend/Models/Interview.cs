using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace backend.Models
{
    public class Interview
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string ApplicationId { get; set; }
        public string JobOfferId { get; set; }
        public string RecruiterId { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; } // video, in-person
        public int Duration { get; set; }
        public string? Location { get; set; }
        public string? MeetingLink { get; set; }
    }
}
