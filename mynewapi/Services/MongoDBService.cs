using mynewapi.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace mynewapi.Services;

public class MongoDBService
{
    private readonly IMongoCollection<User> _users;

    public MongoDBService(IOptions<Mongodriver> mongodriver)
    {
        var cfg = mongodriver?.Value ?? throw new ArgumentNullException(nameof(mongodriver));

        if (string.IsNullOrWhiteSpace(cfg.ConnectionString))
            throw new ArgumentException("MongoDB:ConnectionString is missing.");
        if (string.IsNullOrWhiteSpace(cfg.DatabaseName))
            throw new ArgumentException("MongoDB:DatabaseName is missing.");
        if (string.IsNullOrWhiteSpace(cfg.CollectionName))
            throw new ArgumentException("MongoDB:CollectionName is missing.");

        var client = new MongoClient(cfg.ConnectionString);
        var database = client.GetDatabase(cfg.DatabaseName);
        _users = database.GetCollection<User>(cfg.CollectionName);
    }

    public Task CreateAsync(User user) =>
        _users.InsertOneAsync(user);

    public Task<User?> GetByIdAsync(string id) =>
        string.IsNullOrWhiteSpace(id)
            ? Task.FromResult<User?>(null)
            : _users.Find(u => u.Id == id).FirstOrDefaultAsync();

    public Task<List<User>> GetAsync() =>
        _users.Find(FilterDefinition<User>.Empty).ToListAsync();

    // Kept this method but made it consistent: returns empty list if id is null/empty
    public Task<List<User>> GetAsyncById(string id) =>
        string.IsNullOrWhiteSpace(id)
            ? Task.FromResult(new List<User>())
            : _users.Find(u => u.Id == id).ToListAsync();

    public Task DeleteAsync(string id) =>
        string.IsNullOrWhiteSpace(id)
            ? Task.CompletedTask
            : _users.DeleteOneAsync(u => u.Id == id);
}