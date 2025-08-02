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
        private readonly IMongoCollection<PendingRegistration> _pendingRegistrations;
        public readonly IMongoCollection<ActiveSession> _activeSessions;
        private readonly string _jwtSecret;
        private readonly TwoFactorService _twoFactorService;
        private readonly IEmailService _emailService;

        public AuthService(
            IOptions<MongoDBSettings> mongoDBSettings,
            IConfiguration configuration,
            TwoFactorService twoFactorService,
            IEmailService emailService)
        {
            var mongoClient = new MongoClient(mongoDBSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDBSettings.Value.DatabaseName);
            _users = mongoDatabase.GetCollection<User>("Users");
            _pendingRegistrations = mongoDatabase.GetCollection<PendingRegistration>("PendingRegistrations");
            _activeSessions = mongoDatabase.GetCollection<ActiveSession>("ActiveSessions");
            _jwtSecret = configuration["Jwt:Secret"] ?? "dev_secret";
            _twoFactorService = twoFactorService;
            _emailService = emailService;
        }

        public async Task<(string email, string verificationCode)> InitiateRegistrationAsync(UserRegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new Exception("L'email est requis");

            if (string.IsNullOrWhiteSpace(dto.FirstName))
                throw new Exception("Le prénom est requis");

            if (string.IsNullOrWhiteSpace(dto.LastName))
                throw new Exception("Le nom est requis");

            if (!IsValidEmail(dto.Email))
                throw new Exception("Format d'email invalide");

            if (dto.Password.Length < 6)
                throw new Exception("Le mot de passe doit contenir au moins 6 caractères");

            var existing = await GetByEmailAsync(dto.Email);
            if (existing != null)
                throw new Exception("Cet email est déjà utilisé");

            var code = _twoFactorService.GenerateCode();
            var expiration = _twoFactorService.GetCodeExpiration();

            // Hashage du mot de passe
            var (hash, salt) = HashPassword(dto.Password);

            // Créer une inscription en attente
            var pendingRegistration = new PendingRegistration
            {
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = dto.Role ?? "candidate",
                Phone = dto.Phone,
                Address = dto.Address,
                Education = dto.Education,
                Experience = dto.Experience,
                Skills = dto.Skills,
                Languages = dto.Languages,
                LinkedIn = dto.LinkedIn,
                Portfolio = dto.Portfolio,
                Bio = dto.Bio,
                VerificationCode = code,
                CodeExpiration = expiration
            };

            // Supprimer toute inscription en attente précédente avec cet email
            await _pendingRegistrations.DeleteManyAsync(p => p.Email == dto.Email);
            await _pendingRegistrations.InsertOneAsync(pendingRegistration);

            // Envoyer le code par email
            var emailSubject = "Code de vérification - Inscription";
            var emailBody = $@"
                <h2>Bienvenue {dto.FirstName} !</h2>
                <p>Voici votre code de vérification pour finaliser votre inscription :</p>
                <h3 style='font-size: 24px; color: #4CAF50; padding: 10px; border: 1px solid #4CAF50; border-radius: 5px; display: inline-block;'>{code}</h3>
                <p>Ce code expirera dans 10 minutes.</p>
                <p>Si vous n'avez pas demandé ce code, veuillez ignorer cet email.</p>
            ";
            await _emailService.SendEmailAsync(dto.Email, emailSubject, emailBody);
            await _twoFactorService.SendCodeByEmail(dto.Email, code);

            return (dto.Email, code);
        }

        public async Task<User> CompleteRegistrationAsync(RegisterVerificationDto dto)
        {
            var pending = await _pendingRegistrations.Find(p => p.Email == dto.Email).FirstOrDefaultAsync();
            
            if (pending == null)
                throw new Exception("Aucune inscription en attente trouvée");
                
            if (!_twoFactorService.ValidateCode(dto.Code, pending.VerificationCode, pending.CodeExpiration))
                throw new Exception("Code de vérification invalide ou expiré");

            // Créer l'utilisateur seulement après validation du code
            var user = new User
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Email = pending.Email,
                FirstName = pending.FirstName,
                LastName = pending.LastName,
                PasswordHash = pending.PasswordHash,
                PasswordSalt = pending.PasswordSalt,
                Role = pending.Role,
                Phone = pending.Phone,
                Address = pending.Address,
                Education = pending.Education,
                Experience = pending.Experience,
                Skills = pending.Skills,
                Languages = pending.Languages,
                LinkedIn = pending.LinkedIn,
                Portfolio = pending.Portfolio,
                Bio = pending.Bio,
                CreatedAt = DateTime.UtcNow,
                TwoFactorEnabled = true
            };

            // Supprimer l'inscription en attente et créer l'utilisateur final
            await _pendingRegistrations.DeleteOneAsync(p => p.Id == pending.Id);
            await _users.InsertOneAsync(user);
            
            // On s'assure que toutes les données de l'utilisateur sont bien retournées
            var createdUser = await _users.Find(x => x.Id == user.Id)
                                        .FirstOrDefaultAsync();
            
            return createdUser;
        }

        public async Task<User?> GetByEmailAsync(string email) =>
            await _users.Find(x => x.Email == email).FirstOrDefaultAsync();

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

        private (string hash, string salt) HashPassword(string password)
        {
            byte[] saltBytes = new byte[16];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            var salt = Convert.ToBase64String(saltBytes);

            using var pbkdf2 = new System.Security.Cryptography.Rfc2898DeriveBytes(
                password,
                saltBytes,
                10000,
                System.Security.Cryptography.HashAlgorithmName.SHA256);

            var hash = Convert.ToBase64String(pbkdf2.GetBytes(32));
            return (hash, salt);
        }

        private bool VerifyPassword(string password, string storedHash, string storedSalt)
        {
            var saltBytes = Convert.FromBase64String(storedSalt);

            using var pbkdf2 = new System.Security.Cryptography.Rfc2898DeriveBytes(
                password,
                saltBytes,
                10000,
                System.Security.Cryptography.HashAlgorithmName.SHA256);

            var hash = Convert.ToBase64String(pbkdf2.GetBytes(32));
            return hash == storedHash;
        }

        public async Task<(User? user, bool requiresTwoFactor)> AuthenticateAsync(UserLoginDto dto)
        {
            var user = await GetByEmailAsync(dto.Email);
            if (user == null) return (null, false);

            if (!VerifyPassword(dto.Password, user.PasswordHash, user.PasswordSalt))
                return (null, false);

            if (user.TwoFactorEnabled)
            {
                var code = _twoFactorService.GenerateCode();
                var expiration = _twoFactorService.GetCodeExpiration();
                
                var update = Builders<User>.Update
                    .Set(u => u.TwoFactorCode, code)
                    .Set(u => u.TwoFactorCodeExpiration, expiration);
                
                await _users.UpdateOneAsync(u => u.Id == user.Id, update);
                await _twoFactorService.SendCodeByEmail(user.Email, code);
                
                return (user, true);
            }

            return (user, false);
        }

        public async Task<bool> VerifyTwoFactorCodeAsync(string email, string code)
        {
            var user = await GetByEmailAsync(email);
            if (user == null || user.TwoFactorCode == null) return false;

            if (!_twoFactorService.ValidateCode(code, user.TwoFactorCode, user.TwoFactorCodeExpiration))
                return false;

            // Clear the 2FA code after successful verification
            var update = Builders<User>.Update
                .Set(u => u.TwoFactorCode, null)
                .Set(u => u.TwoFactorCodeExpiration, null);
            
            await _users.UpdateOneAsync(u => u.Id == user.Id, update);
            return true;
        }

        public string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSecret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role),
                    new Claim(ClaimTypes.GivenName, user.FirstName),
                    new Claim(ClaimTypes.Surname, user.LastName),
                    new Claim("Phone", user.Phone ?? ""),
                    new Claim("Address", user.Address ?? ""),
                    new Claim("Education", user.Education ?? ""),
                    new Claim("Experience", user.Experience ?? ""),
                    new Claim("Skills", user.Skills ?? ""),
                    new Claim("Languages", user.Languages ?? ""),
                    new Claim("LinkedIn", user.LinkedIn ?? ""),
                    new Claim("Portfolio", user.Portfolio ?? ""),
                    new Claim("Bio", user.Bio ?? "")
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public async Task<bool> EnableTwoFactorAsync(string userId)
        {
            var update = Builders<User>.Update
                .Set(u => u.TwoFactorEnabled, true);

            var result = await _users.UpdateOneAsync(u => u.Id == userId, update);
            return result.ModifiedCount > 0;
        }

        public async Task<bool> DisableTwoFactorAsync(string userId)
        {
            var update = Builders<User>.Update
                .Set(u => u.TwoFactorEnabled, false)
                .Set(u => u.TwoFactorCode, null)
                .Set(u => u.TwoFactorCodeExpiration, null);

            var result = await _users.UpdateOneAsync(u => u.Id == userId, update);
            return result.ModifiedCount > 0;
        }
    }
}
