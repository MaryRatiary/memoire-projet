using backend.Models;

namespace backend.DTOs
{
    public static class UserExtensions
    {
        public static UserDto ToDto(this User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                CV = user.CV,
                ProfilePicture = user.ProfilePicture,
                ProfilePhotoUrl = user.ProfilePhotoUrl,
                CoverPhotoUrl = user.CoverPhotoUrl,
                CreatedAt = user.CreatedAt,
                LastLogin = user.LastLogin,
                TwoFactorEnabled = user.TwoFactorEnabled
            };
        }
    }
}
