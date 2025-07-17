using backend.DTOs;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("signup")]
        public async Task<IActionResult> Signup(UserRegisterDto dto)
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

                var user = await _authService.RegisterAsync(dto);
                
                // Générer un token pour l'utilisateur nouvellement inscrit
                var token = _authService.GenerateJwtToken(user);
                
                return Ok(new { 
                    id = user.Id,
                    firstName = user.FirstName,
                    lastName = user.LastName,
                    email = user.Email,
                    role = user.Role,
                    token = token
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
                var user = await _authService.AuthenticateAsync(dto);
                if (user == null)
                    return Unauthorized(new { message = "Email ou mot de passe incorrect" });
                
                var token = _authService.GenerateJwtToken(user);
                return Ok(new
                {
                    id = user.Id,
                    firstName = user.FirstName,
                    lastName = user.LastName,
                    email = user.Email,
                    role = user.Role,
                    token
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
