using backend.Models;
using backend.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoDB.Bson;

namespace backend.Services
{
    public class MongoDBService : IMongoDBService
    {
        private readonly IMongoCollection<JobOffer> _jobOffersCollection;

        public MongoDBService(IOptions<MongoDBSettings> mongoDBSettings)
        {
            var mongoClient = new MongoClient(mongoDBSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDBSettings.Value.DatabaseName);
            _jobOffersCollection = mongoDatabase.GetCollection<JobOffer>(mongoDBSettings.Value.CollectionName ?? "JobOffers");
        }

        public async Task CreateJobOffer(JobOffer jobOffer) => await _jobOffersCollection.InsertOneAsync(jobOffer);
        public async Task<List<JobOffer>> GetAsync() => await _jobOffersCollection.Find(_ => true).ToListAsync();
        public async Task<JobOffer?> GetAsync(string id) => await _jobOffersCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        public async Task<List<JobOffer>> GetByRecruiterAsync(string recruiterId) => await _jobOffersCollection.Find(x => x.RecruiterId == recruiterId).ToListAsync();
        public async Task<bool> UpdateAsync(string id, JobOffer updatedJobOffer) => (await _jobOffersCollection.ReplaceOneAsync(x => x.Id == id, updatedJobOffer)).IsAcknowledged;
        public async Task<bool> DeleteAsync(string id) => (await _jobOffersCollection.DeleteOneAsync(x => x.Id == id)).IsAcknowledged;
        public async Task<bool> AddApplicationAsync(string jobOfferId, Application application)
        {
            var update = Builders<JobOffer>.Update.Push(x => x.Applications, application);
            var result = await _jobOffersCollection.UpdateOneAsync(x => x.Id == jobOfferId, update);
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }
        public async Task<List<Application>> GetJobApplicationsAsync(string jobOfferId)
        {
            var job = await _jobOffersCollection.Find(x => x.Id == jobOfferId).FirstOrDefaultAsync();
            return job?.Applications ?? new List<Application>();
        }
        public async Task<JobStats> GetJobStatsAsync(string jobOfferId)
        {
            var job = await _jobOffersCollection.Find(x => x.Id == jobOfferId).FirstOrDefaultAsync();
            return job == null ? new JobStats { JobId = jobOfferId, Views = 0, Applications = 0 } : new JobStats { JobId = jobOfferId, Views = job.Views, Applications = job.Applications?.Count ?? 0 };
        }
        public async Task IncrementViewsAsync(string jobOfferId)
        {
            var update = Builders<JobOffer>.Update.Inc(x => x.Views, 1);
            await _jobOffersCollection.UpdateOneAsync(x => x.Id == jobOfferId, update);
        }

        public async Task<List<JobOffer>> GetSavedJobsForUser(string userId)
        {
            // Find all job offers that have been saved by the user
            var filter = Builders<JobOffer>.Filter.ElemMatch(x => x.SavedBy, userId);
            return await _jobOffersCollection.Find(filter).ToListAsync();
        }

        public IMongoCollection<T> GetCollection<T>(string name)
        {
            var mongoClient = new MongoClient(_jobOffersCollection.Database.Client.Settings);
            var mongoDatabase = mongoClient.GetDatabase(_jobOffersCollection.Database.DatabaseNamespace.DatabaseName);
            return mongoDatabase.GetCollection<T>(name);
        }
    }
}
