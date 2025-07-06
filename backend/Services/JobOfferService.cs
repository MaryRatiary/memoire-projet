using backend.Models;
using backend.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace backend.Services
{
    public class JobOfferService
    {
        private readonly IMongoCollection<JobOffer> _jobOffers;

        public JobOfferService(IOptions<MongoDBSettings> mongoDBSettings)
        {
            var mongoClient = new MongoClient(mongoDBSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDBSettings.Value.DatabaseName);
            _jobOffers = mongoDatabase.GetCollection<JobOffer>("JobOffers");
        }

        public async Task<List<JobOffer>> GetAsync() =>
            await _jobOffers.Find(_ => true).ToListAsync();

        public async Task<JobOffer?> GetAsync(string id) =>
            await _jobOffers.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(JobOffer newJobOffer) =>
            await _jobOffers.InsertOneAsync(newJobOffer);

        public async Task UpdateAsync(string id, JobOffer updatedJobOffer) =>
            await _jobOffers.ReplaceOneAsync(x => x.Id == id, updatedJobOffer);

        public async Task RemoveAsync(string id) =>
            await _jobOffers.DeleteOneAsync(x => x.Id == id);
    }
}
