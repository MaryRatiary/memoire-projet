using backend.DTOs;
using backend.Models;
using backend.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoDB.Bson;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace backend.Services
{
    public class AuthService
    {
        private readonly IMongoCollection<User> _users;
        private readonly string _jwtSecret;

        public AuthService(IOptions<MongoDBSettings> mongoDBSettings, IConfiguration configuration)
        {
            var mongoClient = new MongoClient(mongoDBSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDBSettings.Value.DatabaseName);
            _users = mongoDatabase.GetCollection<User>("Users");
            _jwtSecret = configuration["Jwt:Secret"] ?? "dev_secret";
        }

        public async Task<User?> GetByEmailAsync(string email) =>
            await _users.Find(x => x.Email == email).FirstOrDefaultAsync();

        public async Task<User> RegisterAsync(UserRegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new Exception("L'email est requis");

            if (string.IsNullOrWhiteSpace(dto.FirstName))
                throw new Exception("Le prénom est requis");

            if (string.IsNullOrWhiteSpace(dto.LastName))
                throw new Exception("Le nom est requis");

            if (string.IsNullOrWhiteSpace(dto.Role))
                throw new Exception("Le rôle est requis");

            if (!IsValidEmail(dto.Email))
                throw new Exception("Format d'email invalide");

            if (dto.Password.Length < 6)
                throw new Exception("Le mot de passe doit contenir au moins 6 caractères");

            var existing = await GetByEmailAsync(dto.Email);
            if (existing != null)
                throw new Exception("Email already in use");

            // Générer un nouvel ID pour l'utilisateur
            var newId = ObjectId.GenerateNewId().ToString();

            var user = new User
            {
                Id = newId,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = dto.Role,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                CreatedAt = DateTime.UtcNow
            };

            await _users.InsertOneAsync(user);
            return user;
        }

        public async Task<User?> AuthenticateAsync(UserLoginDto dto)
        {
            var user = await GetByEmailAsync(dto.Email);
            if (user == null) return null;

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return null;

            return user;
        }

        public string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSecret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("id", user.Id),
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim("email", user.Email),
                    new Claim("role", user.Role),
                    new Claim(ClaimTypes.Role, user.Role)
                }),
                Expires = DateTime.UtcNow.AddHours(24),
                IssuedAt = DateTime.UtcNow,
                NotBefore = DateTime.UtcNow,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Audience = "frontend",
                Issuer = "backend"
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

    }
}
