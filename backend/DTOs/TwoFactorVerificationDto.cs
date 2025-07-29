using System.ComponentModel.DataAnnotations;

namespace backend.DTOs
{
    public class TwoFactorVerificationDto
    {
        [Required]
        public required string Email { get; set; }

        [Required]
        public required string Code { get; set; }
    }
}
