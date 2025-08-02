using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace backend.Models
{
    public class PendingRegistration
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

        public required string Email { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string PasswordHash { get; set; }
        public required string PasswordSalt { get; set; }
        public required string Role { get; set; }
        public required string VerificationCode { get; set; }
        public DateTime CodeExpiration { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Education { get; set; }
        public string? Experience { get; set; }
        public string? Skills { get; set; }
        public string? Languages { get; set; }
        public string? LinkedIn { get; set; }
        public string? Portfolio { get; set; }
        public string? Bio { get; set; }
    }
}
