using backend.Models;
using backend.Services;
using backend.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MongoDB.Driver;
using System.Security.Claims;
using System.Text.Json;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public UsersController(UserService userService, IWebHostEnvironment environment)
        {
            _userService = userService;
            _webHostEnvironment = environment;
        }

        [HttpGet]
        public async Task<ActionResult<List<User>>> Get() =>
            await _userService.GetAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> Get(string id)
        {
            var user = await _userService.GetAsync(id);
            if (user is null)
                return NotFound();
            return user;
        }

        [HttpPost]
        public async Task<IActionResult> Post(User newUser)
        {
            await _userService.CreateAsync(newUser);
            return CreatedAtAction(nameof(Get), new { id = newUser.Id }, newUser);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, User updatedUser)
        {
            var user = await _userService.GetAsync(id);
            if (user is null)
                return NotFound();
            updatedUser.Id = user.Id;
            await _userService.UpdateAsync(id, updatedUser);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userService.GetAsync(id);
            if (user is null)
                return NotFound();
            await _userService.RemoveAsync(id);
            return NoContent();
        }

        [Authorize]
        [HttpGet("profile")]
        public async Task<ActionResult<User>> GetProfile([FromServices] AuthService authService)
        {
            // Récupérer le token du cookie
            var token = Request.Cookies["auth_token"];
            if (string.IsNullOrEmpty(token)) return Unauthorized();

            // Vérifier la session en base
            var session = await authService._activeSessions.Find(
                Builders<ActiveSession>.Filter.Eq(s => s.Token, token)
            ).FirstOrDefaultAsync();
            if (session == null || (session.ExpiresAt.HasValue && session.ExpiresAt < DateTime.UtcNow))
            {
                return Unauthorized(new { message = "Session expirée ou invalide" });
            }

            var user = await _userService.GetProfileAsync(User);
            if (user is null)
                return NotFound();
            return user;
        }

        [Authorize]
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto profileDto)
        {
            Console.WriteLine($"[DEBUG] Début de UpdateProfile - Données reçues: {System.Text.Json.JsonSerializer.Serialize(profileDto)}");

            // Get user ID from JWT claims
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            Console.WriteLine($"[DEBUG] UserId extrait du token: {userId}");
            
            if (string.IsNullOrEmpty(userId))
            {
                Console.WriteLine("[ERROR] UserId non trouvé dans le token");
                return Unauthorized(new { message = "Utilisateur non authentifié" });
            }

            var currentUser = await _userService.GetAsync(userId);
            Console.WriteLine($"[DEBUG] Utilisateur trouvé dans la BD: {currentUser != null}");
            
            if (currentUser == null)
            {
                Console.WriteLine($"[ERROR] Utilisateur {userId} non trouvé dans la base");
                return NotFound(new { message = "Utilisateur non trouvé" });
            }

            Console.WriteLine($"[DEBUG] Données actuelles de l'utilisateur: {System.Text.Json.JsonSerializer.Serialize(currentUser)}");
            
            var beforeUpdate = JsonSerializer.Serialize(currentUser);

            // Update all fields, including empty strings, but preserve fields that are explicitly null in the DTO
            if (profileDto.FirstName != null) currentUser.FirstName = profileDto.FirstName;
            if (profileDto.LastName != null) currentUser.LastName = profileDto.LastName;
            if (profileDto.Email != null) currentUser.Email = profileDto.Email;
            if (profileDto.Role != null) currentUser.Role = profileDto.Role;
            if (profileDto.Phone != null) currentUser.Phone = profileDto.Phone;
            if (profileDto.Address != null) currentUser.Address = profileDto.Address;
            if (profileDto.Education != null) currentUser.Education = profileDto.Education;
            if (profileDto.Experience != null) currentUser.Experience = profileDto.Experience;
            if (profileDto.Skills != null) currentUser.Skills = profileDto.Skills;
            if (profileDto.Languages != null) currentUser.Languages = profileDto.Languages;
            if (profileDto.LinkedIn != null) currentUser.LinkedIn = profileDto.LinkedIn;
            if (profileDto.Portfolio != null) currentUser.Portfolio = profileDto.Portfolio;
            if (profileDto.Bio != null) currentUser.Bio = profileDto.Bio;

            // Log changes for debugging
            Console.WriteLine("[DEBUG] État avant la mise à jour:");
            Console.WriteLine(beforeUpdate);
            Console.WriteLine("[DEBUG] État après la mise à jour:");
            Console.WriteLine(JsonSerializer.Serialize(currentUser));
            
            Console.WriteLine("[DEBUG] Début de la mise à jour des champs photo");
            
            // Mise à jour des photos même si null (pour permettre la suppression)
            currentUser.ProfilePhotoUrl = profileDto.ProfilePhotoUrl;
            currentUser.ProfilePhotoData = profileDto.ProfilePhotoData;
            currentUser.CoverPhotoUrl = profileDto.CoverPhotoUrl;
            currentUser.CoverPhotoData = profileDto.CoverPhotoData;
            
            Console.WriteLine("[DEBUG] Champs photos mis à jour");
            Console.WriteLine($"[DEBUG] ProfilePhotoUrl: {currentUser.ProfilePhotoUrl ?? "null"}");
            Console.WriteLine($"[DEBUG] CoverPhotoUrl: {currentUser.CoverPhotoUrl ?? "null"}");
            
            Console.WriteLine("[DEBUG] Tentative de sauvegarde dans la base de données");
            try
            {
                await _userService.UpdateAsync(userId, currentUser);
                Console.WriteLine("[DEBUG] Sauvegarde réussie");
                Console.WriteLine($"[DEBUG] Données finales de l'utilisateur: {System.Text.Json.JsonSerializer.Serialize(currentUser)}");
                return Ok(currentUser);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Erreur lors de la sauvegarde: {ex.Message}");
                Console.WriteLine($"[ERROR] StackTrace: {ex.StackTrace}");
                return StatusCode(500, new { message = "Erreur lors de la mise à jour du profil", error = ex.Message });
            }
        }

        [Authorize]
        [HttpPatch("profile/photo")]
        public async Task<IActionResult> UpdateProfilePhoto([FromBody] PhotoBase64Dto dto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized();
                }

                // Convertir l'image en base64 si ce n'est pas déjà fait
                string base64Data = dto.PhotoData;
                if (string.IsNullOrEmpty(base64Data))
                {
                    // Si aucune donnée base64 n'est fournie, essayer de lire le fichier
                    if (!string.IsNullOrEmpty(dto.PhotoUrl))
                    {
                        var filePath = Path.Combine(_webHostEnvironment.WebRootPath, dto.PhotoUrl.TrimStart('/'));
                        if (System.IO.File.Exists(filePath))
                        {
                            var bytes = await System.IO.File.ReadAllBytesAsync(filePath);
                            base64Data = Convert.ToBase64String(bytes);
                        }
                    }
                }

                var result = await _userService.UpdateProfilePhotoAsync(userId, dto.PhotoUrl, base64Data);
                if (!result)
                {
                    return BadRequest("Failed to update profile photo");
                }

                return Ok(new { message = "Profile photo updated successfully", photoUrl = dto.PhotoUrl, photoData = base64Data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating profile photo: {ex.Message}");
            }
        }

        [Authorize]
        [HttpPatch("profile/photo-data")]
        public async Task<IActionResult> UpdateProfilePhotoData([FromBody] PhotoBase64Dto dto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "Utilisateur non authentifié" });
                }

                var user = await _userService.GetAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "Utilisateur non trouvé" });
                }

                // Générer un nom de fichier unique
                var fileName = $"{Guid.NewGuid()}.jpg";
                var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "profiles", fileName);

                // Créer le dossier s'il n'existe pas
                var directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Convertir la Base64 en bytes et sauvegarder le fichier
                var imageBytes = Convert.FromBase64String(dto.Base64Data);
                await System.IO.File.WriteAllBytesAsync(filePath, imageBytes);

                // Mettre à jour l'URL de la photo dans la base de données
                var photoUrl = $"/uploads/profiles/{fileName}";
                user.ProfilePhotoUrl = photoUrl;
                await _userService.UpdateAsync(userId, user);

                return Ok(new { message = "Photo de profil mise à jour avec succès", photoUrl });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating profile photo: {ex.Message}");
                return StatusCode(500, new { message = "Erreur lors de la mise à jour de la photo de profil" });
            }
        }

        [Authorize]
        [HttpPatch("profile/cover-data")]
        public async Task<IActionResult> UpdateCoverPhotoData([FromBody] PhotoBase64Dto dto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "Utilisateur non authentifié" });
                }

                var user = await _userService.GetAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "Utilisateur non trouvé" });
                }

                // Générer un nom de fichier unique
                var fileName = $"{Guid.NewGuid()}.jpg";
                var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "covers", fileName);

                // Créer le dossier s'il n'existe pas
                var directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Convertir la Base64 en bytes et sauvegarder le fichier
                var imageBytes = Convert.FromBase64String(dto.Base64Data);
                await System.IO.File.WriteAllBytesAsync(filePath, imageBytes);

                // Mettre à jour l'URL de la photo dans la base de données
                var photoUrl = $"/uploads/covers/{fileName}";
                user.CoverPhotoUrl = photoUrl;
                await _userService.UpdateAsync(userId, user);

                return Ok(new { message = "Photo de couverture mise à jour avec succès", photoUrl });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating cover photo: {ex.Message}");
                return StatusCode(500, new { message = "Erreur lors de la mise à jour de la photo de couverture" });
            }
        }
    }
}
