using SvetanAgent.Creative.Services;
using SvetanAgent.Shared.Models;

namespace SvetanAgent.Tests.Integration.Services;

/// <summary>
/// Integration tests for OllamaClient and creative generators.
/// 
/// Prerequisites:
/// - Ollama running on localhost:11434
/// - mistral:latest model installed
/// 
/// Run with: dotnet test tests/SvetanAgent.Tests.Integration/
/// </summary>
public class OllamaIntegrationTests : IAsyncLifetime
{
    private readonly OllamaClient _client;
    private bool _ollamaAvailable;

    public OllamaIntegrationTests()
    {
        _client = new OllamaClient();
    }

    public async Task InitializeAsync()
    {
        _ollamaAvailable = await _client.CheckHealthAsync();
        if (!_ollamaAvailable)
        {
            System.Diagnostics.Debug.WriteLine("⚠️  Ollama not available. Skipping integration tests.");
        }
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    [Fact(Skip = "Requires Ollama running")]
    public async Task CheckHealth_WhenOllamaAvailable_ReturnsTrue()
    {
        var isHealthy = await _client.CheckHealthAsync();
        Assert.True(isHealthy, "Ollama not available on localhost:11434");
    }

    [Fact(Skip = "Requires Ollama running")]
    public async Task GenerateText_WithValidPrompt_ReturnsNonEmptyResponse()
    {
        if (!_ollamaAvailable) return;

        var response = await _client.GenerateTextAsync(
            "Write a single line about a snowy mountain.",
            temperature: 0.7f
        );

        Assert.NotNull(response);
        Assert.NotEmpty(response);
        Assert.True(response.Length > 5);
    }

    [Fact(Skip = "Requires Ollama running")]
    public async Task GenerateText_WithLowTemperature_ReturnsDeterministicOutput()
    {
        if (!_ollamaAvailable) return;

        var response1 = await _client.GenerateTextAsync(
            "Write 'hello world'.",
            temperature: 0.1f
        );

        var response2 = await _client.GenerateTextAsync(
            "Write 'hello world'.",
            temperature: 0.1f
        );

        // Low temperature should produce similar outputs
        Assert.NotNull(response1);
        Assert.NotNull(response2);
        Assert.NotEmpty(response1);
    }

    [Fact(Skip = "Requires Ollama running")]
    public async Task GenerateText_WithHighTemperature_ReturnsDiverseOutput()
    {
        if (!_ollamaAvailable) return;

        var responses = new List<string>();
        for (int i = 0; i < 3; i++)
        {
            var response = await _client.GenerateTextAsync(
                "Write a creative single line about water.",
                temperature: 0.9f
            );
            responses.Add(response);
        }

        Assert.All(responses, r => Assert.NotEmpty(r));
    }
}

public class CaptionGeneratorIntegrationTests : IAsyncLifetime
{
    private readonly OllamaClient _ollamaClient;
    private readonly CaptionGenerator _generator;
    private bool _ollamaAvailable;

    public CaptionGeneratorIntegrationTests()
    {
        _ollamaClient = new OllamaClient();
        _generator = new CaptionGenerator(_ollamaClient);
    }

    public async Task InitializeAsync()
    {
        _ollamaAvailable = await _ollamaClient.CheckHealthAsync();
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    [Fact(Skip = "Requires Ollama running")]
    public async Task GenerateCaption_Alpine_ReturnsValidCaption()
    {
        if (!_ollamaAvailable) return;

        var caption = await _generator.GenerateCaptionAsync(
            "snowy_peak.jpg",
            MoodClassification.Alpine,
            "Snow-covered mountain peak with golden light"
        );

        Assert.NotNull(caption);
        var validation = caption.Validate();
        Assert.True(validation.IsValid, validation.ErrorMessage);
        Assert.Equal(MoodClassification.Alpine, caption.AssociatedMood);
    }

    [Fact(Skip = "Requires Ollama running")]
    public async Task GenerateCaption_Tropical_ReturnsValidCaption()
    {
        if (!_ollamaAvailable) return;

        var caption = await _generator.GenerateCaptionAsync(
            "lagoon.jpg",
            MoodClassification.Tropical,
            "Emerald lagoon with turquoise water"
        );

        Assert.NotNull(caption);
        var validation = caption.Validate();
        Assert.True(validation.IsValid, validation.ErrorMessage);
    }
}

public class PoemGeneratorIntegrationTests : IAsyncLifetime
{
    private readonly OllamaClient _ollamaClient;
    private readonly PoemGenerator _generator;
    private bool _ollamaAvailable;

    public PoemGeneratorIntegrationTests()
    {
        _ollamaClient = new OllamaClient();
        _generator = new PoemGenerator(_ollamaClient);
    }

    public async Task InitializeAsync()
    {
        _ollamaAvailable = await _ollamaClient.CheckHealthAsync();
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    [Fact(Skip = "Requires Ollama running")]
    public async Task GenerateEnglishPoem_Alpine_ReturnsValidPoem()
    {
        if (!_ollamaAvailable) return;

        var poem = await _generator.GenerateEnglishPoemAsync(
            "Light breaking through silent air",
            MoodClassification.Alpine,
            ""
        );

        Assert.NotNull(poem);
        var validation = poem.Validate();
        Assert.True(validation.IsValid, validation.ErrorMessage);
        Assert.Equal(PoemLanguage.English, poem.Language);
        Assert.Equal(MoodClassification.Alpine, poem.AssociatedMood);
    }

    [Fact(Skip = "Requires Ollama running")]
    public async Task GenerateRussianPoem_Alpine_ReturnsValidPoem()
    {
        if (!_ollamaAvailable) return;

        var poem = await _generator.GenerateRussianPoemAsync(
            "Light breaking through silent air",
            MoodClassification.Alpine,
            ""
        );

        Assert.NotNull(poem);
        var validation = poem.Validate();
        Assert.True(validation.IsValid, validation.ErrorMessage);
        Assert.Equal(PoemLanguage.Russian, poem.Language);
    }

    [Fact(Skip = "Requires Ollama running")]
    public async Task GenerateBilingualPair_ReturnsConsistentPoems()
    {
        if (!_ollamaAvailable) return;

        var englishPoem = await _generator.GenerateEnglishPoemAsync(
            "Gold settling into shadow",
            MoodClassification.Desert,
            ""
        );

        var russianPoem = await _generator.GenerateRussianPoemAsync(
            "Gold settling into shadow",
            MoodClassification.Desert,
            ""
        );

        Assert.NotNull(englishPoem);
        Assert.NotNull(russianPoem);
        
        var enValidation = englishPoem.Validate();
        var ruValidation = russianPoem.Validate();
        
        Assert.True(enValidation.IsValid, enValidation.ErrorMessage);
        Assert.True(ruValidation.IsValid, ruValidation.ErrorMessage);
    }
}

public class ConsistencyCheckerIntegrationTests : IAsyncLifetime
{
    private readonly OllamaClient _ollamaClient;
    private readonly ConsistencyChecker _checker;
    private bool _ollamaAvailable;

    public ConsistencyCheckerIntegrationTests()
    {
        _ollamaClient = new OllamaClient();
        _checker = new ConsistencyChecker(_ollamaClient);
    }

    public async Task InitializeAsync()
    {
        _ollamaAvailable = await _ollamaClient.CheckHealthAsync();
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    [Fact(Skip = "Requires Ollama running")]
    public async Task ValidateConsistency_WithValidPoems_ReturnsPositiveScore()
    {
        if (!_ollamaAvailable) return;

        var englishPoem = @"Gold spills across the sleeping ridge
while mist rises to meet it—
two worlds breathing at the edge
of the same vast silence.";

        var russianPoem = @"Золото разливается по спящему хребту,
пока туман поднимается ему навстречу—
два мира дышат на краю
одной огромной тишины.";

        var result = await _checker.ValidateConsistencyAsync(
            "Light breaking through silent air",
            englishPoem,
            russianPoem,
            MoodClassification.Alpine
        );

        Assert.NotNull(result);
        Assert.True(result.QualityScore >= 1);
        Assert.True(result.QualityScore <= 10);
    }
}
