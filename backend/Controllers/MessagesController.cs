using backend.DTOs;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly MessageService _messageService;

    public MessagesController(MessageService messageService)
    {
        _messageService = messageService;
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage([FromForm] MessageDto messageDto)
    {
        var senderId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (senderId == null)
        {
            return Unauthorized();
        }

        var message = await _messageService.SendMessageAsync(senderId, messageDto);
        
        if (message == null)
        {
            return BadRequest("Impossible d'envoyer le message.");
        }

        return Ok(message);
    }

    [HttpGet("conversation/{partnerId}")]
    public async Task<IActionResult> GetConversation(string partnerId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }

        var conversation = await _messageService.GetConversationAsync(userId, partnerId);
        return Ok(conversation);
    }

    [HttpGet("conversations")]
    public async Task<IActionResult> GetConversations()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }

        var conversations = await _messageService.GetConversationsAsync(userId);
        return Ok(conversations);
    }
}