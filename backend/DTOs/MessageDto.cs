using Microsoft.AspNetCore.Http;

namespace backend.DTOs
{
    public class MessageDto
    {
        public required string RecipientId { get; set; }
        public required string Content { get; set; }
        public string? ParentMessageId { get; set; }
        public IFormFile? Attachment { get; set; }
    }
}
