using SvetanAgent.Shared.Models;

namespace SvetanAgent.Creative.Services;

public interface ICaptionGenerator
{
    Task<Caption> GenerateCaptionAsync(Photo photo, Mood mood);
}

public class CaptionGenerator : ICaptionGenerator
{
    private readonly ILlmClient _llmClient;
    private readonly string _captionPromptTemplate;
    
    public CaptionGenerator(ILlmClient llmClient, string promptsPath = "./prompts")
    {
        _llmClient = llmClient;
        _captionPromptTemplate = File.Exists($"{promptsPath}/caption.txt")
            ? File.ReadAllText($"{promptsPath}/caption.txt")
            : GetDefaultCaptionPrompt();
    }
    
    public async Task<Caption> GenerateCaptionAsync(Photo photo, Mood mood)
    {
        var moodDescription = MoodClassification.GetMoodDescription(mood);
        
        var prompt = _captionPromptTemplate
            .Replace("{mood}", mood.ToString())
            .Replace("{moodDescription}", moodDescription);
        
        try
        {
            var response = await _llmClient.GenerateAsync(prompt);
            var captionText = ExtractCaption(response);
            
            var caption = new Caption { Text = captionText, AssociatedMood = mood };
            caption.WordCount = captionText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length;
            caption.Validate();
            
            return caption;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to generate caption: {ex.Message}", ex);
        }
    }
    
    private string ExtractCaption(string response)
    {
        // Clean up the response
        var lines = response.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
        var captionLine = lines.FirstOrDefault()?.Trim() ?? response.Trim();
        
        // Remove "Caption:" prefix if present
        if (captionLine.StartsWith("Caption:", StringComparison.OrdinalIgnoreCase))
            captionLine = captionLine.Substring("Caption:".Length).Trim();
        
        return captionLine;
    }
    
    private string GetDefaultCaptionPrompt() =>
        @"You are a creative photographer and poet. Generate a single-line, mood-driven caption.

RULES:
- ONE line, no punctuation, capitalized
- 4–8 words (punchy)
- Evoke MOOD, not description
- NO clichés

MOOD: {mood}
MOOD DESCRIPTION: {moodDescription}

Caption:";
}
