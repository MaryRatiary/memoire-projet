using System.ComponentModel.DataAnnotations;

namespace backend.DTOs
{
    public class UpdateProfileDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Education { get; set; }
        public string? Experience { get; set; }
        public string? Skills { get; set; }
        public string? Languages { get; set; }
        public string? LinkedIn { get; set; }
        public string? Portfolio { get; set; }
        public string? Bio { get; set; }
        public string? ProfilePhotoUrl { get; set; }
        public string? ProfilePhotoData { get; set; }
        public string? CoverPhotoUrl { get; set; }
        public string? CoverPhotoData { get; set; }
    }
}
