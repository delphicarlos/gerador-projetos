using ChocoGenerator.API.Models;
using ChocoGenerator.API.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ChocoGenerator.API.Services;

public class ImplementationService
{
    private readonly IMongoCollection<Implementation> _collection;
    private readonly AzureDevOpsService _adoService;

    public ImplementationService(IOptions<MongoDbSettings> mongoDbSettings, AzureDevOpsService adoService)
    {
        var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
        var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

        _collection = mongoDatabase.GetCollection<Implementation>("Implementations");
        _adoService = adoService;
    }

    public async Task<List<Implementation>> GetByUserAsync(string userId) =>
        await _collection.Find(x => x.UserId == userId).ToListAsync();

    public async Task<Implementation?> GetAsync(string id) =>
        await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Implementation implementation) =>
        await _collection.InsertOneAsync(implementation);

    public async Task UpdateAsync(string id, Implementation updatedImplementation) =>
        await _collection.ReplaceOneAsync(x => x.Id == id, updatedImplementation);

    public async Task AdvanceStageAsync(string id)
    {
        var implementation = await GetAsync(id);
        if (implementation == null) return;

        if (implementation.CurrentStage < ImplementationStage.Completed)
        {
            implementation.CurrentStage++;
            implementation.UpdatedAt = DateTime.UtcNow;
            
            // TODO: Trigger Azure DevOps update here
            // await _adoService.UpdateWorkItemAsync(...)

            await UpdateAsync(id, implementation);
        }
    }

    public async Task RegressStageAsync(string id)
    {
        var implementation = await GetAsync(id);
        if (implementation == null) return;

        if (implementation.CurrentStage > ImplementationStage.ContextInquiry)
        {
            implementation.CurrentStage--;
            implementation.UpdatedAt = DateTime.UtcNow;
            await UpdateAsync(id, implementation);
        }
    }

    public async Task AddChatMessageAsync(string id, string role, string content)
    {
        var filter = Builders<Implementation>.Filter.Eq(x => x.Id, id);
        var update = Builders<Implementation>.Update
            .Push(x => x.ChatHistory, new ChatMessage { Role = role, Content = content })
            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        await _collection.UpdateOneAsync(filter, update);
    }
}
