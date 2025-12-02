using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration; // Added this using statement as IConfiguration is used
using ChocoGenerator.API.Models;

namespace ChocoGenerator.API.Services;

public class LLMService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private const string OpenRouterUrl = "https://openrouter.ai/api/v1/chat/completions";

    public LLMService(IConfiguration configuration)
    {
        _httpClient = new HttpClient();
        _apiKey = configuration["OpenRouterSettings:ApiKey"] ?? "";
    }

    public async Task<string> GenerateContentAsync(string systemPrompt, List<ChatMessage> chatHistory)
    {
        if (string.IsNullOrEmpty(_apiKey))
        {
            var lastMessage = chatHistory.LastOrDefault()?.Content ?? "No message";
            return "[LLM Mock] OpenRouter API Key not configured. Message received: " + lastMessage;
        }

        var messages = new List<object>
        {
            new { role = "system", content = systemPrompt }
        };

        foreach (var msg in chatHistory)
        {
            messages.Add(new { role = msg.Role, content = msg.Content });
        }

        var requestBody = new
        {
            model = "openai/gpt-3.5-turbo", // Or any other model supported by OpenRouter
            messages = messages
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        // OpenRouter specific headers
        _httpClient.DefaultRequestHeaders.Add("HTTP-Referer", "http://localhost:4201"); 
        _httpClient.DefaultRequestHeaders.Add("X-Title", "Choco Generator");

        var response = await _httpClient.PostAsync(OpenRouterUrl, content);
        
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            return $"[Error] LLM API Failed: {response.StatusCode} - {error}";
        }

        var responseString = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(responseString);
        var reply = doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        return reply ?? "[Error] Empty response from LLM";
    }
}
