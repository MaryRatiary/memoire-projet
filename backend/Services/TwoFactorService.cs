using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using backend.Services;

namespace backend.Services
{
    public class TwoFactorService
    {
        private const int CODE_LENGTH = 6;
        private const int CODE_EXPIRATION_MINUTES = 10;
        private readonly IEmailService _emailService;

        public TwoFactorService(IEmailService emailService)
        {
            _emailService = emailService;
        }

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

        // Send the 2FA code by email using the configured IEmailService
        public async Task SendCodeByEmail(string email, string code)
        {
            // build a simple HTML body
            var subject = "Code de vérification - Career Portal";
            var body = $@"
                <p>Bonjour,</p>
                <p>Votre code de vérification est :</p>
                <h2 style='font-size:24px; color:#2b6cb0'>{code}</h2>
                <p>Ce code expirera dans {CODE_EXPIRATION_MINUTES} minutes.</p>
            ";

            try
            {
                if (_emailService != null)
                {
                    await _emailService.SendEmailAsync(email, subject, body);
                    Console.WriteLine($"Email 2FA envoyé à {email}");
                }
                else
                {
                    Console.WriteLine("IEmailService non disponible, envoi par console uniquement.");
                    Console.WriteLine($"Code 2FA envoyé à {email}: {code}");
                }
            }
            catch (Exception ex)
            {
                // Log exception and fallback to console output
                Console.WriteLine($"Erreur lors de l'envoi de l'email 2FA à {email}: {ex.Message}");
                Console.WriteLine($"Code 2FA (fallback) pour {email}: {code}");
            }
        }
    }
}
