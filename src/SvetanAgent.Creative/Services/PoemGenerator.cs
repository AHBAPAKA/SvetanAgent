using SvetanAgent.Shared.Models;

namespace SvetanAgent.Creative.Services;

public interface IPoemGenerator
{
    Task<Poem> GenerateEnglishPoemAsync(Photo photo, Mood mood, Caption caption);
    Task<Poem> GenerateRussianPoemAsync(Photo photo, Mood mood, Caption caption, Poem englishPoem);
}

public class PoemGenerator : IPoemGenerator
{
    private readonly ILlmClient _llmClient;
    private readonly string _englishPoemTemplate;
    private readonly string _russianPoemTemplate;
    
    public PoemGenerator(ILlmClient llmClient, string promptsPath = "./prompts")
    {
        _llmClient = llmClient;
        _englishPoemTemplate = File.Exists($"{promptsPath}/english-poem.txt")
            ? File.ReadAllText($"{promptsPath}/english-poem.txt")
            : GetDefaultEnglishPrompt();
        _russianPoemTemplate = File.Exists($"{promptsPath}/russian-poem.txt")
            ? File.ReadAllText($"{promptsPath}/russian-poem.txt")
            : GetDefaultRussianPrompt();
    }
    
    public async Task<Poem> GenerateEnglishPoemAsync(Photo photo, Mood mood, Caption caption)
    {
        var moodDescription = MoodClassification.GetMoodDescription(mood);
        
        var prompt = _englishPoemTemplate
            .Replace("{mood}", mood.ToString())
            .Replace("{moodDescription}", moodDescription)
            .Replace("{caption}", caption.Text);
        
        try
        {
            var response = await _llmClient.GenerateAsync(prompt);
            var lines = ExtractPoemLines(response);
            
            var poem = new Poem { Language = Language.English, Lines = lines, AssociatedMood = mood };
            poem.Validate();
            
            return poem;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to generate English poem: {ex.Message}", ex);
        }
    }
    
    public async Task<Poem> GenerateRussianPoemAsync(Photo photo, Mood mood, Caption caption, Poem englishPoem)
    {
        var moodDescription = MoodClassification.GetMoodDescription(mood);
        var englishPoemText = englishPoem.GetFullPoem();
        
        var prompt = _russianPoemTemplate
            .Replace("{mood}", mood.ToString())
            .Replace("{moodDescription}", moodDescription)
            .Replace("{caption}", caption.Text)
            .Replace("{englishPoem}", englishPoemText);
        
        try
        {
            var response = await _llmClient.GenerateAsync(prompt);
            var lines = ExtractPoemLines(response);
            
            var poem = new Poem { Language = Language.Russian, Lines = lines, AssociatedMood = mood };
            poem.Validate();
            
            return poem;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to generate Russian poem: {ex.Message}", ex);
        }
    }
    
    private string[] ExtractPoemLines(string response)
    {
        var lines = response
            .Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Trim())
            .Where(l => !l.StartsWith("Poem:", StringComparison.OrdinalIgnoreCase))
            .Where(l => !l.StartsWith("Russian Poem:", StringComparison.OrdinalIgnoreCase))
            .Where(l => l.Length > 0)
            .ToList();
        
        // Take first 4 lines
        if (lines.Count > 4)
            lines = lines.Take(4).ToList();
        
        // Pad if needed
        while (lines.Count < 4)
            lines.Add("");
        
        return lines.ToArray();
    }
    
    private string GetDefaultEnglishPrompt() =>
        @"Write a 4-line English poem evoking a mood.

RULES:
- Exactly 4 lines
- Airy, cinematic flow
- 8–12 syllables per line
- Evoke MOOD, not description
- NO clichés
- Soft geography

MOOD: {mood}
MOOD DESCRIPTION: {moodDescription}
CAPTION: {caption}

Poem:";
    
    private string GetDefaultRussianPrompt() =>
        @"Write a 4-line Russian poem evoking a mood.

RULES:
- Exactly 4 lines
- Lyrical, melodic
- 8–12 syllables per line
- Adapted, not translated
- NO clichés
- Consistent metaphors with English poem

MOOD: {mood}
MOOD DESCRIPTION: {moodDescription}
CAPTION: {caption}
ENGLISH POEM:
{englishPoem}

Russian Poem:";
}
