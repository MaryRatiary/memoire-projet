using System.ComponentModel.DataAnnotations;

namespace backend.DTOs
{
    public class RegisterVerificationDto
    {
        [Required]
        public required string Email { get; set; }

        [Required]
        public required string Code { get; set; }

        public required UserRegisterDto RegistrationData { get; set; }
    }
}
