using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace backend.Models
{
    public class JobOffer
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        
        [BsonRequired]
        public required string Title { get; set; }
        
        [BsonRequired]
        public required string Description { get; set; }
        
        [BsonRequired]
        public required string Company { get; set; }
        
        [BsonRequired]
        public required string Location { get; set; }
        
        public DateTime PostedDate { get; set; }
        
        [BsonRequired]
        public required string[] Tags { get; set; }
    }
}
