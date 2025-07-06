using backend.Models;
using backend.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Services
{
    public class NotificationService
    {
        private readonly IMongoCollection<Notification> _notifications;

        public NotificationService(IOptions<MongoDBSettings> mongoDBSettings)
        {
            var mongoClient = new MongoClient(mongoDBSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDBSettings.Value.DatabaseName);
            _notifications = mongoDatabase.GetCollection<Notification>("Notifications");
        }

        public async Task<List<Notification>> GetByUserIdAsync(string userId) =>
            await _notifications.Find(x => x.UserId == userId).SortByDescending(x => x.CreatedAt).ToListAsync();

        public async Task<int> GetUnreadCountAsync(string userId) =>
            (int)await _notifications.CountDocumentsAsync(x => x.UserId == userId && !x.IsRead);

        public async Task MarkAsReadAsync(string notificationId)
        {
            var update = Builders<Notification>.Update.Set(x => x.IsRead, true);
            await _notifications.UpdateOneAsync(x => x.Id == notificationId, update);
        }

        public async Task MarkAllAsReadAsync(string userId)
        {
            var update = Builders<Notification>.Update.Set(x => x.IsRead, true);
            await _notifications.UpdateManyAsync(x => x.UserId == userId && !x.IsRead, update);
        }
    }
}
