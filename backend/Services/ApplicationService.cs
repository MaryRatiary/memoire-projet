using backend.Models;
using backend.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace backend.Services
{
    public class ApplicationService
    {
        private readonly IMongoCollection<Application> _applications;

        public ApplicationService(IOptions<MongoDBSettings> mongoDBSettings)
        {
            var mongoClient = new MongoClient(mongoDBSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDBSettings.Value.DatabaseName);
            _applications = mongoDatabase.GetCollection<Application>("Applications");
        }

        public async Task<List<Application>> GetAsync() =>
            await _applications.Find(_ => true).ToListAsync();

        public async Task<Application?> GetAsync(string id) =>
            await _applications.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task<List<Application>> GetByUserIdAsync(string userId) =>
            await _applications.Find(x => x.UserId == userId).ToListAsync();

        public async Task<List<Application>> GetByJobOfferIdAsync(string jobOfferId) =>
            await _applications.Find(x => x.JobOfferId == jobOfferId).ToListAsync();

        public async Task CreateAsync(Application newApplication) =>
            await _applications.InsertOneAsync(newApplication);

        public async Task UpdateAsync(string id, Application updatedApplication) =>
            await _applications.ReplaceOneAsync(x => x.Id == id, updatedApplication);

        public async Task RemoveAsync(string id) =>
            await _applications.DeleteOneAsync(x => x.Id == id);

        public async Task UpdateStatusAsync(string id, string status)
        {
            var update = Builders<Application>.Update
                .Set(a => a.Status, status)
                .Set(a => a.UpdatedAt, DateTime.UtcNow);
            
            await _applications.UpdateOneAsync(x => x.Id == id, update);
        }
    }
}
