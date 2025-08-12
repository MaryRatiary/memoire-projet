using backend.DTOs;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
public class AuthController : ControllerBase
{
    // Helper pour placer le token dans un cookie sécurisé
    private void SetAuthCookie(string token)
    {
        var isDev = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";
        var options = new CookieOptions
        {
            HttpOnly = true,
            Secure = !isDev, // false en dev, true en prod
            SameSite = isDev ? SameSiteMode.Lax : SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(7)
        };
        Response.Cookies.Append(
            "auth_token",
            token,
            options
        );
        _logger.LogInformation($"[COOKIE] auth_token envoyé: {token}");
    // (ne rien mettre ici, on continue la classe)
}
        private readonly AuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(AuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("signup/initiate")]
        public async Task<IActionResult> InitiateSignup(UserRegisterDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { message = "Données d'inscription invalides", errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
                }

                if (string.IsNullOrEmpty(dto.Role) || !new[] { "recruiter", "candidate" }.Contains(dto.Role.ToLower()))
                {
                    return BadRequest(new { message = "Le rôle doit être 'recruiter' ou 'candidate'" });
                }

                // Normaliser le rôle
                dto.Role = dto.Role.ToLower();

                var (email, _) = await _authService.InitiateRegistrationAsync(dto);
                
                return Ok(new { 
                    message = "Code de vérification envoyé",
                    email = email
                });
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("déjà utilisé"))
                {
                    return Conflict(new { message = "Cette adresse email est déjà utilisée" });
                }
                return BadRequest(new { message = "Erreur lors de l'inscription: " + ex.Message });
            }
        }

        [HttpPost("signup/complete")]
        public async Task<IActionResult> CompleteSignup([FromBody] RegisterVerificationDto dto)
        {
            try
            {
                var user = await _authService.CompleteRegistrationAsync(dto);
                var token = _authService.GenerateJwtToken(user);
                SetAuthCookie(token);
                // Enregistrer la session en base
                var session = new ActiveSession
                {
                    UserId = user.Id,
                    Token = token,
                    CreatedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.AddDays(7)
                };
                await _authService._activeSessions.InsertOneAsync(session);
                return Ok(new { 
                    message = "Inscription terminée avec succès",
                    token = token,
                    user = user.ToDto()
                });
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Email already in use"))
                {
                    return Conflict(new { message = "Cette adresse email est déjà utilisée" });
                }
                return BadRequest(new { message = "Erreur lors de l'inscription: " + ex.Message });
            }
        }

        [HttpPost("signin")]
        public async Task<IActionResult> Signin(UserLoginDto dto)
        {
            try
            {
                _logger.LogInformation($"Tentative de connexion pour l'email: {dto.Email}");
                
                var (user, requiresTwoFactor) = await _authService.AuthenticateAsync(dto);
                
                if (user == null)
                {
                    _logger.LogWarning($"Échec de connexion pour l'email: {dto.Email} - Utilisateur non trouvé ou mot de passe incorrect");
                    return Unauthorized(new { message = "Email ou mot de passe incorrect" });
                }

                if (requiresTwoFactor)
                {
                    _logger.LogInformation($"2FA requis pour l'email: {dto.Email}");
                    return Ok(new { requiresTwoFactor = true, email = user.Email });
                }

                var token = _authService.GenerateJwtToken(user);
                _logger.LogInformation($"Token généré pour l'utilisateur: {user.Id}");
                
                SetAuthCookie(token);
                _logger.LogInformation("Cookie d'authentification défini");

                // Enregistrer la session en base
                var session = new ActiveSession
                {
                    UserId = user.Id,
                    Token = token,
                    CreatedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.AddDays(7)
                };
                await _authService._activeSessions.InsertOneAsync(session);
                _logger.LogInformation($"Session créée pour l'utilisateur: {user.Id}");

                var response = new AuthResult { Token = token, User = user.ToDto() };
                _logger.LogInformation("Connexion réussie, envoi de la réponse");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la connexion pour l'email: {dto.Email}");
                return StatusCode(500, new { message = "Une erreur est survenue lors de la connexion", details = ex.Message });
            }
        }

        [HttpPost("verify-2fa")]
        public async Task<IActionResult> VerifyTwoFactor([FromBody] TwoFactorVerificationDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { message = "Email et code requis" });
                }

                var user = await _authService.GetByEmailAsync(dto.Email);
                if (user == null)
                    return BadRequest(new { message = "Utilisateur non trouvé" });

                var isValid = await _authService.VerifyTwoFactorCodeAsync(dto.Email, dto.Code);
                if (!isValid)
                    return BadRequest(new { message = "Code invalide ou expiré" });

                var token = _authService.GenerateJwtToken(user);
                SetAuthCookie(token);
                _logger.LogInformation($"[COOKIE] auth_token envoyé après 2FA: {token}");
                // Enregistrer la session en base
                var session = new ActiveSession
                {
                    UserId = user.Id,
                    Token = token,
                    CreatedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.AddDays(7)
                };
                await _authService._activeSessions.InsertOneAsync(session);
                // Log la réception du cookie dans la requête suivante
                var receivedToken = Request.Cookies["auth_token"];
                _logger.LogInformation($"[COOKIE] auth_token reçu dans la requête: {receivedToken}");
                return Ok(new {
                    token = token,
                    user = user.ToDto(),
                    message = "Authentification réussie"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la vérification 2FA");
                return StatusCode(500, new { message = "Une erreur est survenue lors de la vérification" });
            }
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var token = Request.Cookies["auth_token"];
            if (!string.IsNullOrEmpty(token))
            {
                await _authService._activeSessions.DeleteOneAsync(x => x.Token == token);
            }
            Response.Cookies.Delete("auth_token");
            return Ok(new { message = "Déconnecté" });
        }
    }
}
