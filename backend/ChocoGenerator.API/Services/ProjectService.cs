using ChocoGenerator.API.Models;
using ChocoGenerator.API.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ChocoGenerator.API.Services;

public class ProjectService
{
    private readonly IMongoCollection<Project> _projectsCollection;

    public ProjectService(IOptions<MongoDbSettings> mongoDbSettings)
    {
        var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
        var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

        _projectsCollection = mongoDatabase.GetCollection<Project>("Projects");
    }

    public async Task<List<Project>> GetAsync() =>
        await _projectsCollection.Find(_ => true).ToListAsync();

    public async Task<Project?> GetAsync(string id) =>
        await _projectsCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Project newProject) =>
        await _projectsCollection.InsertOneAsync(newProject);

    public async Task UpdateAsync(string id, Project updatedProject) =>
        await _projectsCollection.ReplaceOneAsync(x => x.Id == id, updatedProject);

    public async Task RemoveAsync(string id) =>
        await _projectsCollection.DeleteOneAsync(x => x.Id == id);
}
