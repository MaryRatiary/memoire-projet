
using backend.Models;
using backend.Services;
using backend.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;

        public UsersController(UserService userService)
        {
            _userService = userService;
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
        public async Task<ActionResult<User>> GetProfile()
        {
            var user = await _userService.GetProfileAsync(User);
            if (user is null)
                return NotFound();
            return user;
        }

        [Authorize]
        [HttpPatch("profile/name")]
        public async Task<IActionResult> UpdateName([FromBody] NameUpdateDto dto)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            var ok = await _userService.UpdateProfileAsync(userId, dto.FirstName, dto.LastName);
            if (!ok) return NotFound();
            return NoContent();
        }

        [Authorize]
        [HttpPatch("profile/photo")]
        public async Task<IActionResult> UpdateProfilePhoto([FromForm] PhotoUploadDto dto)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            // Ici, il faudrait gérer l'upload réel du fichier et stocker l'URL
            var ok = await _userService.UpdateProfilePhotoAsync(userId, dto.PhotoUrl);
            if (!ok) return NotFound();
            return NoContent();
        }

        [Authorize]
        [HttpPatch("profile/cover")]
        public async Task<IActionResult> UpdateCoverPhoto([FromForm] PhotoUploadDto dto)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            // Ici, il faudrait gérer l'upload réel du fichier et stocker l'URL
            var ok = await _userService.UpdateCoverPhotoAsync(userId, dto.PhotoUrl);
            if (!ok) return NotFound();
            return NoContent();
        }

        [Authorize]
        [HttpPatch("profile/photo-data")]
        public async Task<IActionResult> UpdateProfilePhotoData([FromBody] PhotoBase64Dto dto)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            var ok = await _userService.UpdateProfilePhotoDataAsync(userId, dto.Base64Data);
            if (!ok) return NotFound();
            return NoContent();
        }

        [Authorize]
        [HttpPatch("profile/cover-data")]
        public async Task<IActionResult> UpdateCoverPhotoData([FromBody] PhotoBase64Dto dto)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            var ok = await _userService.UpdateCoverPhotoDataAsync(userId, dto.Base64Data);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}
