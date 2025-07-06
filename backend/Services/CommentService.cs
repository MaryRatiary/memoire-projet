using backend.Models;
using backend.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace backend.Services
{
    public class CommentService
    {
        private readonly IMongoCollection<Comment> _comments;

        public CommentService(IOptions<MongoDBSettings> mongoDBSettings)
        {
            var mongoClient = new MongoClient(mongoDBSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDBSettings.Value.DatabaseName);
            _comments = mongoDatabase.GetCollection<Comment>("Comments");
        }

        public async Task<List<Comment>> GetByJobOfferIdAsync(string jobOfferId) =>
            await _comments.Find(x => x.JobOfferId == jobOfferId).ToListAsync();

        public async Task CreateAsync(Comment newComment) =>
            await _comments.InsertOneAsync(newComment);
    }
}
