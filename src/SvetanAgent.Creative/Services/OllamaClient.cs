using System.Text.Json;
using System.Text;

namespace SvetanAgent.Creative.Services;

public class OllamaRequest
{
    public required string Model { get; set; }
    public required string Prompt { get; set; }
    public bool Stream { get; set; } = false;
    public float Temperature { get; set; } = 0.7f;
}

public class OllamaResponse
{
    public required string Response { get; set; }
    public string? Model { get; set; }
}

public interface ILlmClient
{
    Task<string> GenerateAsync(string prompt, string? model = null);
    Task<bool> HealthCheckAsync();
}

public class OllamaClient : ILlmClient
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly string _defaultModel;
    
    public OllamaClient(string baseUrl = "http://localhost:11434", string defaultModel = "mistral")
    {
        _baseUrl = baseUrl;
        _defaultModel = defaultModel;
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(300) };
    }
    
    public async Task<string> GenerateAsync(string prompt, string? model = null)
    {
        return await GenerateTextAsync(prompt, temperature: 0.7f, model: model);
    }

    public async Task<string> GenerateTextAsync(string prompt, float temperature = 0.7f, string? model = null)
    {
        var modelToUse = model ?? _defaultModel;
        
        var request = new OllamaRequest
        {
            Model = modelToUse,
            Prompt = prompt,
            Stream = false,
            Temperature = temperature
        };
        
        try
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync($"{_baseUrl}/api/generate", content);
            response.EnsureSuccessStatusCode();
            
            var responseText = await response.Content.ReadAsStringAsync();
            var ollamaResponse = JsonSerializer.Deserialize<OllamaResponse>(responseText);
            
            return ollamaResponse?.Response?.Trim() ?? "";
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException($"Ollama API error: {ex.Message}", ex);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException($"Failed to parse Ollama response: {ex.Message}", ex);
        }
    }
    
    public async Task<bool> CheckHealthAsync()
    {
        return await HealthCheckAsync();
    }
    
    public async Task<bool> HealthCheckAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/api/tags");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}

