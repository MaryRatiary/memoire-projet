using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    [BsonIgnoreExtraElements]
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public required string Id { get; set; }

        [Required]
        [BsonElement("FirstName")]
        public required string FirstName { get; set; }

        [Required]
        [BsonElement("LastName")]
        public required string LastName { get; set; }

        [Required]
        [BsonElement("Email")]
        public required string Email { get; set; }

        [Required]
        [BsonElement("PasswordHash")]
        public required string PasswordHash { get; set; }

        [Required]
        [BsonElement("PasswordSalt")]
        public required string PasswordSalt { get; set; }

        [Required]
        [BsonElement("Role")]
        public required string Role { get; set; }

        [BsonElement("Phone")]
        public string? Phone { get; set; }

        [BsonElement("Address")]
        public string? Address { get; set; }

        [BsonElement("Education")]
        public string? Education { get; set; }

        [BsonElement("Experience")]
        public string? Experience { get; set; }

        [BsonElement("Skills")]
        public string? Skills { get; set; }

        [BsonElement("Languages")]
        public string? Languages { get; set; }

        [BsonElement("LinkedIn")]
        public string? LinkedIn { get; set; }

        [BsonElement("Portfolio")]
        public string? Portfolio { get; set; }

        [BsonElement("Bio")]
        public string? Bio { get; set; }

        [BsonElement("CV")]
        public string? CV { get; set; }

        [BsonElement("ProfilePicture")]
        public string? ProfilePicture { get; set; }

        [BsonElement("CoverPhotoUrl")]
        public string? CoverPhotoUrl { get; set; }

        [BsonElement("ProfilePhotoUrl")]
        public string? ProfilePhotoUrl { get; set; }

        [BsonElement("ProfilePhotoData")]
        public string? ProfilePhotoData { get; set; } // base64

        [BsonElement("CoverPhotoData")]
        public string? CoverPhotoData { get; set; } // base64

        [BsonElement("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("LastLogin")]
        public DateTime? LastLogin { get; set; }

        [BsonElement("TwoFactorEnabled")]
        public bool TwoFactorEnabled { get; set; }

        [BsonElement("TwoFactorSecret")]
        public string? TwoFactorSecret { get; set; }

        [BsonElement("TwoFactorCode")]
        public string? TwoFactorCode { get; set; }

        [BsonElement("TwoFactorCodeExpiration")]
        public DateTime? TwoFactorCodeExpiration { get; set; }
    }
}
