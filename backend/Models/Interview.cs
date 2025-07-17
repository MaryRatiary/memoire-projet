using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class Interview
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public required string Id { get; set; }

        [Required]
        [BsonElement("ApplicationId")]
        public required string ApplicationId { get; set; }

        [Required]
        [BsonElement("JobOfferId")]
        public required string JobOfferId { get; set; }

        [Required]
        [BsonElement("RecruiterId")]
        public required string RecruiterId { get; set; }

        [BsonElement("ScheduledDate")]
        public DateTime ScheduledDate { get; set; }

        [Required]
        [BsonElement("Type")]
        public required string Type { get; set; }

        [BsonElement("Status")]
        public string? Status { get; set; }

        [BsonElement("Notes")]
        public string? Notes { get; set; }

        [BsonElement("Location")]
        public string? Location { get; set; }

        [BsonElement("Link")]
        public string? Link { get; set; }
    }
}
