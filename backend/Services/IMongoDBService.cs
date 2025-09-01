using MongoDB.Driver;
using backend.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Services
{
    public interface IMongoDBService
    {
        Task CreateJobOffer(JobOffer jobOffer);
        Task<List<JobOffer>> GetAsync();
        Task<JobOffer?> GetAsync(string id);
        Task<List<JobOffer>> GetByRecruiterAsync(string recruiterId);
        Task<bool> UpdateAsync(string id, JobOffer updatedJobOffer);
        Task<bool> DeleteAsync(string id);
        Task<bool> AddApplicationAsync(string jobOfferId, Application application);
        Task<List<Application>> GetJobApplicationsAsync(string jobOfferId);
        Task<JobStats> GetJobStatsAsync(string jobOfferId);
        Task IncrementViewsAsync(string jobOfferId);
        Task<List<JobOffer>> GetSavedJobsForUser(string userId);
        IMongoCollection<T> GetCollection<T>(string name);
    }
}
