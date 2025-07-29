using System;
using System.Security.Cryptography;
using System.Text;

namespace backend.Services
{
    public class TwoFactorService
    {
        private const int CODE_LENGTH = 6;
        private const int CODE_EXPIRATION_MINUTES = 10;

        public string GenerateCode()
        {
            var random = new Random();
            var code = random.Next(0, 999999).ToString("D6");
            return code;
        }

        public DateTime GetCodeExpiration()
        {
            return DateTime.UtcNow.AddMinutes(CODE_EXPIRATION_MINUTES);
        }

        public bool ValidateCode(string inputCode, string storedCode, DateTime? expirationTime)
        {
            if (string.IsNullOrEmpty(inputCode) || string.IsNullOrEmpty(storedCode) || !expirationTime.HasValue)
                return false;

            if (DateTime.UtcNow > expirationTime.Value)
                return false;

            return inputCode == storedCode;
        }

        // Cette méthode simule l'envoi d'email. Dans un environnement de production,
        // vous devriez implémenter un véritable service d'envoi d'emails
        public Task SendCodeByEmail(string email, string code)
        {
            Console.WriteLine($"Code 2FA envoyé à {email}: {code}");
            return Task.CompletedTask;
        }
    }
}
