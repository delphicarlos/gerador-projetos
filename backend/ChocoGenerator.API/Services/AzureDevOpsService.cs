namespace ChocoGenerator.API.Services;

public class AzureDevOpsService
{
    // Placeholder for Azure DevOps integration
    // Will implement actual HTTP calls later
    public async Task CreateWorkItemAsync(string project, string title, string description, string pat, string orgUrl)
    {
        // TODO: Implement ADO API call
        await Task.CompletedTask;
    }

    public async Task UpdateWorkItemAsync(string id, string status, string pat, string orgUrl)
    {
        // TODO: Implement ADO API call
        await Task.CompletedTask;
    }
}
