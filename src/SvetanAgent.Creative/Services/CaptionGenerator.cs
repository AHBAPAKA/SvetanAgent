using SvetanAgent.Shared.Models;

namespace SvetanAgent.Creative.Services;

public interface ICaptionGenerator
{
    Task<Caption> GenerateCaptionAsync(string photoName, MoodClassification mood, string photoDescription);
}

public class CaptionGenerator : ICaptionGenerator
{
    private readonly OllamaClient _llmClient;
    private readonly string _captionPromptTemplate;
    
    public CaptionGenerator(OllamaClient llmClient, string promptsPath = "./prompts")
    {
        _llmClient = llmClient;
        _captionPromptTemplate = File.Exists($"{promptsPath}/caption.txt")
            ? File.ReadAllText($"{promptsPath}/caption.txt")
            : GetDefaultCaptionPrompt();
    }
    
    public async Task<Caption> GenerateCaptionAsync(string photoName, MoodClassification mood, string photoDescription)
    {
        var moodDescription = mood.GetDescription();
        
        var prompt = _captionPromptTemplate
            .Replace("{mood}", mood.ToString())
            .Replace("{moodDescription}", moodDescription)
            .Replace("{photoName}", photoName)
            .Replace("{photoDescription}", photoDescription);
        
        try
        {
            var response = await _llmClient.GenerateTextAsync(prompt, temperature: 0.7f);
            var captionText = ExtractCaption(response);
            
            var caption = new Caption { Text = captionText, AssociatedMood = mood };
            var validation = caption.Validate();
            
            if (!validation.IsValid)
            {
                captionText = $"{mood.GetDescription().Split(',')[0].Trim()} light";
                caption = new Caption { Text = captionText, AssociatedMood = mood };
            }
            
            return caption;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to generate caption: {ex.Message}", ex);
        }
    }
    
    private string ExtractCaption(string response)
    {
        var lines = response.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
        var captionLine = lines.FirstOrDefault()?.Trim() ?? response.Trim();
        
        if (captionLine.StartsWith("Caption:", StringComparison.OrdinalIgnoreCase))
            captionLine = captionLine.Substring("Caption:".Length).Trim();
        
        return captionLine;
    }
    
    private string GetDefaultCaptionPrompt() =>
        @"You are a creative poet and photographer. Generate a single-line, mood-driven caption for a travel photo.

RULES:
- ONE line only, no punctuation, Capitalized
- 4–8 words (punchy and impactful)
- Evoke MOOD and emotion, never literal description
- NO clichés: avoid 'breathtaking', 'magical', 'stunning', 'inspiring', 'majestic'
- No place names (soft geography)

MOOD: {mood}
MOOD DESCRIPTION: {moodDescription}
PHOTO: {photoName}
DESCRIPTION: {photoDescription}

Caption:";
}
