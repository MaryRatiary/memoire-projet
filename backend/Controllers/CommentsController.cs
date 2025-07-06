using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly CommentService _commentService;

        public CommentsController(CommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet("job/{jobOfferId}")]
        public async Task<ActionResult<List<Comment>>> GetByJobOfferId(string jobOfferId) =>
            await _commentService.GetByJobOfferIdAsync(jobOfferId);

        [HttpPost]
        public async Task<IActionResult> Post(Comment newComment)
        {
            await _commentService.CreateAsync(newComment);
            return Ok(newComment);
        }
    }
}
