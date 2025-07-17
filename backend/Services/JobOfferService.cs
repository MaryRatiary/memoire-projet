using backend.Models;
using backend.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoDB.Bson;

namespace backend.Services
{
    public class JobOfferService
    {
        private readonly IMongoCollection<JobOffer> _jobOffersCollection;
        private readonly ILogger<JobOfferService> _logger;

        public JobOfferService(IOptions<MongoDBSettings> mongoDBSettings, ILogger<JobOfferService> logger)
        {
            _logger = logger;
            try
            {
                var mongoClient = new MongoClient(mongoDBSettings.Value.ConnectionString);
                var mongoDatabase = mongoClient.GetDatabase(mongoDBSettings.Value.DatabaseName);
                _jobOffersCollection = mongoDatabase.GetCollection<JobOffer>(mongoDBSettings.Value.CollectionName ?? "JobOffers");
                
                CreateIndexes();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initializing MongoDB connection");
                throw;
            }
        }

        private void CreateIndexes()
        {
            try
            {
                var indexes = new[]
                {
                    new CreateIndexModel<JobOffer>(
                        Builders<JobOffer>.IndexKeys.Ascending(x => x.RecruiterId)),
                    new CreateIndexModel<JobOffer>(
                        Builders<JobOffer>.IndexKeys.Ascending(x => x.Ministry)),
                    new CreateIndexModel<JobOffer>(
                        Builders<JobOffer>.IndexKeys.Ascending(x => x.Location))
                };

                _jobOffersCollection.Indexes.CreateMany(indexes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating indexes");
            }
        }

        public async Task<List<JobOffer>> GetAsync()
        {
            try
            {
                return await _jobOffersCollection.Find(_ => true).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all job offers");
                return new List<JobOffer>();
            }
        }

        public async Task<JobOffer?> GetAsync(string id)
        {
            try
            {
                return await _jobOffersCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving job offer {Id}", id);
                return null;
            }
        }

        public async Task<List<JobOffer>> GetByRecruiterAsync(string recruiterId)
        {
            try
            {
                return await _jobOffersCollection.Find(x => x.RecruiterId == recruiterId).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recruiter job offers {RecruiterId}", recruiterId);
                return new List<JobOffer>();
            }
        }

        public async Task<JobOffer?> CreateAsync(JobOffer jobOffer)
        {
            try
            {
                await _jobOffersCollection.InsertOneAsync(jobOffer);
                return jobOffer;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating job offer");
                return null;
            }
        }

        public async Task<bool> UpdateAsync(string id, JobOffer updatedJobOffer)
        {
            try
            {
                var result = await _jobOffersCollection.ReplaceOneAsync(x => x.Id == id, updatedJobOffer);
                return result.IsAcknowledged && result.ModifiedCount > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating job offer {Id}", id);
                return false;
            }
        }

        public async Task<bool> DeleteAsync(string id)
        {
            try
            {
                var result = await _jobOffersCollection.DeleteOneAsync(x => x.Id == id);
                return result.IsAcknowledged && result.DeletedCount > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting job offer {Id}", id);
                return false;
            }
        }

        public async Task<JobStats> GetJobStatsAsync(string jobId)
        {
            try
            {
                var job = await _jobOffersCollection.Find(x => x.Id == jobId).FirstOrDefaultAsync();
                if (job == null)
                    return new JobStats { JobId = jobId, Views = 0, Applications = 0 };

                return new JobStats
                {
                    JobId = jobId,
                    Views = job.Views,
                    Applications = job.Applications?.Count ?? 0
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting job stats for {JobId}", jobId);
                return new JobStats { JobId = jobId, Views = 0, Applications = 0 };
            }
        }

        public async Task<List<Application>> GetJobApplicationsAsync(string jobId)
        {
            try
            {
                var job = await _jobOffersCollection.Find(x => x.Id == jobId).FirstOrDefaultAsync();
                return job?.Applications ?? new List<Application>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting applications for job {JobId}", jobId);
                return new List<Application>();
            }
        }

        // Méthode pour incrémenter le compteur de vues
        public async Task IncrementViewsAsync(string jobId)
        {
            try
            {
                var update = Builders<JobOffer>.Update.Inc(x => x.Views, 1);
                await _jobOffersCollection.UpdateOneAsync(x => x.Id == jobId, update);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error incrementing views for job {JobId}", jobId);
            }
        }

        // Méthode pour ajouter une candidature
        public async Task<bool> AddApplicationAsync(string jobId, Application application)
        {
            try
            {
                var update = Builders<JobOffer>.Update.Push(x => x.Applications, application);
                var result = await _jobOffersCollection.UpdateOneAsync(x => x.Id == jobId, update);
                return result.IsAcknowledged && result.ModifiedCount > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding application to job {JobId}", jobId);
                return false;
            }
        }
    }
}
