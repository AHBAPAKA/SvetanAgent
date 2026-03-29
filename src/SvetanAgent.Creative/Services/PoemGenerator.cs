using SvetanAgent.Shared.Models;

namespace SvetanAgent.Creative.Services;

public interface IPoemGenerator
{
    Task<Poem> GenerateEnglishPoemAsync(string caption, MoodClassification mood, string photoDescription);
    Task<Poem> GenerateRussianPoemAsync(string caption, MoodClassification mood, string photoDescription);
}

public class PoemGenerator : IPoemGenerator
{
    private readonly OllamaClient _llmClient;
    private readonly string _englishPoemTemplate;
    private readonly string _russianPoemTemplate;
    
    public PoemGenerator(OllamaClient llmClient, string promptsPath = "./prompts")
    {
        _llmClient = llmClient;
        _englishPoemTemplate = File.Exists($"{promptsPath}/english-poem.txt")
            ? File.ReadAllText($"{promptsPath}/english-poem.txt")
            : GetDefaultEnglishPrompt();
        _russianPoemTemplate = File.Exists($"{promptsPath}/russian-poem.txt")
            ? File.ReadAllText($"{promptsPath}/russian-poem.txt")
            : GetDefaultRussianPrompt();
    }
    
    public async Task<Poem> GenerateEnglishPoemAsync(string caption, MoodClassification mood, string photoDescription)
    {
        var moodDescription = mood.GetDescription();
        
        var prompt = _englishPoemTemplate
            .Replace("{mood}", mood.ToString())
            .Replace("{moodDescription}", moodDescription)
            .Replace("{caption}", caption)
            .Replace("{photoDescription}", photoDescription);
        
        try
        {
            var response = await _llmClient.GenerateTextAsync(prompt, temperature: 0.8f);
            var poemText = ExtractPoem(response);
            
            var poem = new Poem { Language = PoemLanguage.English, Text = poemText, AssociatedMood = mood };
            poem.Validate();
            
            return poem;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to generate English poem: {ex.Message}", ex);
        }
    }
    
    public async Task<Poem> GenerateRussianPoemAsync(string caption, MoodClassification mood, string photoDescription)
    {
        var moodDescription = mood.GetDescription();
        
        var prompt = _russianPoemTemplate
            .Replace("{mood}", mood.ToString())
            .Replace("{moodDescription}", moodDescription)
            .Replace("{caption}", caption)
            .Replace("{photoDescription}", photoDescription);
        
        try
        {
            var response = await _llmClient.GenerateTextAsync(prompt, temperature: 0.8f);
            var poemText = ExtractPoem(response);
            
            var poem = new Poem { Language = PoemLanguage.Russian, Text = poemText, AssociatedMood = mood };
            poem.Validate();
            
            return poem;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to generate Russian poem: {ex.Message}", ex);
        }
    }
    
    private string ExtractPoem(string response)
    {
        // Ollama sometimes returns literal \n escape sequences instead of real newlines
        var normalized = response.Replace("\\n", "\n");

        var lines = normalized.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
        
        var poemLines = new List<string>();
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (!trimmed.StartsWith("Poem:", StringComparison.OrdinalIgnoreCase) && 
                !trimmed.StartsWith("English Poem:", StringComparison.OrdinalIgnoreCase) &&
                !trimmed.StartsWith("Russian Poem:", StringComparison.OrdinalIgnoreCase) &&
                !trimmed.StartsWith("Стихотворение:", StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrEmpty(trimmed))
            {
                poemLines.Add(trimmed);
            }
        }
        
        return string.Join("\n", poemLines.Take(4));
    }
    
    private string GetDefaultEnglishPrompt() =>
        @"You are a lyrical poet. Generate a 4-line English poem that is mood-driven, not descriptive.

RULES:
- Exactly 4 lines
- 8–12 syllables per line (flexible)
- Airy, cinematic flow
- Use soft verbs: drift, whisper, breathe, rise, reflect
- Emotional imagery over literal description
- NO clichés
- Soft geography (avoid place names)

MOOD: {mood}
MOOD DESCRIPTION: {moodDescription}
CAPTION: {caption}

Poem:";

    private string GetDefaultRussianPrompt() =>
        @"Ты лирический поэт. Напиши стихотворение из 4 строк на русском языке.

ПРАВИЛА:
- Ровно 4 строки
- 8-12 слогов в строке (гибко)
- Лирическая, мелодичная ритмика
- Приспособлена к русской фонетике
- Адаптирована, не переведена
- Эмоциональный вес над точностью
- БЕЗ клише
- Мягкая география

НАСТРОЕНИЕ: {mood}
ОПИСАНИЕ: {moodDescription}
НАЗВАНИЕ: {caption}

Стихотворение:";
}
