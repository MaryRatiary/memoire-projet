using System;
using System.IO;
using backend.Models;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace backend.Services
{
    public class MessageService
    {
        private readonly IMongoCollection<Message> _messages;
        private readonly IMongoCollection<User> _users;

        private readonly IWebHostEnvironment _hostingEnvironment;

        public MessageService(IMongoDBService mongoDBService, IWebHostEnvironment hostingEnvironment)
        {
            _messages = mongoDBService.GetCollection<Message>("Messages");
            _users = mongoDBService.GetCollection<User>("Users");
            _hostingEnvironment = hostingEnvironment;
        }

        public async Task<Message> SendMessageAsync(string senderId, DTOs.MessageDto messageDto)
        {
            string? attachmentUrl = null;
            string? attachmentType = null;

            if (messageDto.Attachment != null)
            {
                var uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + messageDto.Attachment.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await messageDto.Attachment.CopyToAsync(fileStream);
                }

                attachmentUrl = $"/uploads/{uniqueFileName}";
                attachmentType = messageDto.Attachment.ContentType;
            }

            var message = new Message
            {
                SenderId = senderId,
                RecipientId = messageDto.RecipientId,
                Content = messageDto.Content,
                SentAt = DateTime.UtcNow,
                ParentMessageId = messageDto.ParentMessageId,
                AttachmentUrl = attachmentUrl,
                AttachmentType = attachmentType
            };

            await _messages.InsertOneAsync(message);
            return message;
        }

        public async Task<List<Message>> GetConversationAsync(string userId, string partnerId)
        {
            var filter = Builders<Message>.Filter.Or(
                Builders<Message>.Filter.And(
                    Builders<Message>.Filter.Eq(m => m.SenderId, userId),
                    Builders<Message>.Filter.Eq(m => m.RecipientId, partnerId)
                ),
                Builders<Message>.Filter.And(
                    Builders<Message>.Filter.Eq(m => m.SenderId, partnerId),
                    Builders<Message>.Filter.Eq(m => m.RecipientId, userId)
                )
            );

            return await _messages.Find(filter).SortBy(m => m.SentAt).ToListAsync();
        }

        public async Task<List<object>> GetConversationsAsync(string userId)
        {
            var sentMessages = await _messages.Find(m => m.SenderId == userId).Project(m => m.RecipientId).ToListAsync();
            var receivedMessages = await _messages.Find(m => m.RecipientId == userId).Project(m => m.SenderId).ToListAsync();

            var partnerIds = sentMessages.Concat(receivedMessages).Distinct().ToList();

            var conversations = new List<object>();

            foreach (var partnerId in partnerIds)
            {
                var partner = await _users.Find(u => u.Id == partnerId).FirstOrDefaultAsync();
                if (partner != null)
                {
                    var lastMessage = await _messages.Find(m => 
                        (m.SenderId == userId && m.RecipientId == partnerId) || 
                        (m.SenderId == partnerId && m.RecipientId == userId))
                        .SortByDescending(m => m.SentAt)
                        .FirstOrDefaultAsync();

                    var partnerName = (partner.FirstName ?? "") + (string.IsNullOrEmpty(partner.LastName) ? "" : " " + partner.LastName);

                    conversations.Add(new 
                    {
                        PartnerId = partner.Id,
                        PartnerName = partnerName,
                        LastMessage = lastMessage?.Content,
                        LastMessageAt = lastMessage?.SentAt
                    });
                }
            }

            return conversations.OrderByDescending(c => ((dynamic)c).LastMessageAt).ToList();
        }
    }
}
