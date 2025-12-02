using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ChocoGenerator.API.Models;

public class Project
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsSeparated { get; set; }

    public string? FrontendRepo { get; set; }
    public string? BackendRepo { get; set; }
    public string? GitToken { get; set; }

    public string? AzureDevOpsUrl { get; set; }
    public string? AzureDevOpsProject { get; set; }
    public string? AzureDevOpsToken { get; set; }

    public string? FrontendLanguage { get; set; }
    public string? BackendLanguage { get; set; }

    public List<string> Databases { get; set; } = new();

    public string? BackendContext { get; set; }
    public string? FrontendContext { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
