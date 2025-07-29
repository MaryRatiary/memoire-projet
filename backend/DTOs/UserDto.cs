namespace backend.DTOs
{
    public class UserDto
    {
        public required string Id { get; set; }
        public required string Email { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Role { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? CV { get; set; }
        public string? ProfilePicture { get; set; }
        public string? ProfilePhotoUrl { get; set; }
        public string? CoverPhotoUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLogin { get; set; }
        public bool TwoFactorEnabled { get; set; }
    }
}
