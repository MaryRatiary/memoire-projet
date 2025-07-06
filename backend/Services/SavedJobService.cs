using backend.Models;
using backend.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Services
{
    public class SavedJobService
    {
        private readonly IMongoCollection<SavedJob> _savedJobs;

        public SavedJobService(IOptions<MongoDBSettings> mongoDBSettings)
        {
            var mongoClient = new MongoClient(mongoDBSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDBSettings.Value.DatabaseName);
            _savedJobs = mongoDatabase.GetCollection<SavedJob>("SavedJobs");
        }

        public async Task<List<SavedJob>> GetByUserIdAsync(string userId) =>
            await _savedJobs.Find(x => x.UserId == userId).ToListAsync();

        public async Task<SavedJob?> GetByUserAndJobAsync(string userId, string jobOfferId) =>
            await _savedJobs.Find(x => x.UserId == userId && x.JobOfferId == jobOfferId).FirstOrDefaultAsync();

        public async Task CreateAsync(SavedJob savedJob) =>
            await _savedJobs.InsertOneAsync(savedJob);

        public async Task RemoveAsync(string userId, string jobOfferId) =>
            await _savedJobs.DeleteOneAsync(x => x.UserId == userId && x.JobOfferId == jobOfferId);
    }
}
