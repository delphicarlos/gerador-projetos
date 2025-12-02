using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ChocoGenerator.API.Models;

public class Implementation
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    public string ProjectId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public ImplementationStage CurrentStage { get; set; } = ImplementationStage.ContextInquiry;

    public List<ChatMessage> ChatHistory { get; set; } = new();

    public Dictionary<string, object> StageData { get; set; } = new();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public class ChatMessage
{
    public string Role { get; set; } = string.Empty; // "user" or "system"
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public enum ImplementationStage
{
    ContextInquiry = 1,
    Requirements = 2,
    UserStories = 3,
    TestScenarios = 4,
    LayoutGeneration = 5,
    Architecture = 6,
    CodingStrategy = 7,
    BranchCreation = 8,
    Coding = 9,
    UnitTests = 10,
    StressTest = 11,
    Completed = 12
}
