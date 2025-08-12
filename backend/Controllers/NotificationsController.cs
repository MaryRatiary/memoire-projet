using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using System.Security.Claims;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly NotificationService _notificationService;

        public NotificationsController(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Notification>>> GetUserNotifications()
        {
            var token = Request.Cookies["auth_token"];
            if (string.IsNullOrEmpty(token)) return Unauthorized(new { message = "Token manquant" });

            var authService = HttpContext.RequestServices.GetService(typeof(AuthService)) as AuthService;
            if (authService == null || authService._activeSessions == null) 
                return StatusCode(500, new { message = "Service d'authentification non disponible" });

            var session = await authService._activeSessions.Find(
                Builders<ActiveSession>.Filter.Eq(s => s.Token, token)
            ).FirstOrDefaultAsync();
            if (session == null || (session.ExpiresAt.HasValue && session.ExpiresAt < DateTime.UtcNow))
                return Unauthorized(new { message = "Session expirée ou invalide" });

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized(new { message = "Utilisateur non identifié" });
            var notifications = await _notificationService.GetByUserIdAsync(userId);
            return notifications;
        }

        [HttpGet("unread-count")]
        public async Task<ActionResult<int>> GetUnreadCount()
        {
            var token = Request.Cookies["auth_token"];
            if (string.IsNullOrEmpty(token)) return Unauthorized();
            var authService = HttpContext.RequestServices.GetService(typeof(AuthService)) as AuthService;
            if (authService == null || authService._activeSessions == null) 
                return StatusCode(500, new { message = "Service d'authentification non disponible" });

            var session = await authService._activeSessions.Find(
                Builders<ActiveSession>.Filter.Eq(s => s.Token, token)
            ).FirstOrDefaultAsync();
            if (session == null || (session.ExpiresAt.HasValue && session.ExpiresAt < DateTime.UtcNow))
                return Unauthorized(new { message = "Session expirée ou invalide" });
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            var count = await _notificationService.GetUnreadCountAsync(userId);
            return count;
        }

        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkAsRead(string id)
        {
            var token = Request.Cookies["auth_token"];
            if (string.IsNullOrEmpty(token)) return Unauthorized();
            var authService = HttpContext.RequestServices.GetService(typeof(AuthService)) as AuthService;
            if (authService == null || authService._activeSessions == null) 
                return StatusCode(500, new { message = "Service d'authentification non disponible" });

            var session = await authService._activeSessions.Find(
                Builders<ActiveSession>.Filter.Eq(s => s.Token, token)
            ).FirstOrDefaultAsync();
            if (session == null || (session.ExpiresAt.HasValue && session.ExpiresAt < DateTime.UtcNow))
                return Unauthorized(new { message = "Session expirée ou invalide" });
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            await _notificationService.MarkAsReadAsync(id);
            return NoContent();
        }

        [HttpPut("read-all")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var token = Request.Cookies["auth_token"];
            if (string.IsNullOrEmpty(token)) return Unauthorized();
            var authService = HttpContext.RequestServices.GetService(typeof(AuthService)) as AuthService;
            if (authService == null || authService._activeSessions == null) 
                return StatusCode(500, new { message = "Service d'authentification non disponible" });

            var session = await authService._activeSessions.Find(
                Builders<ActiveSession>.Filter.Eq(s => s.Token, token)
            ).FirstOrDefaultAsync();
            if (session == null || (session.ExpiresAt.HasValue && session.ExpiresAt < DateTime.UtcNow))
                return Unauthorized(new { message = "Session expirée ou invalide" });
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            await _notificationService.MarkAllAsReadAsync(userId);
            return NoContent();
        }
    }
}
