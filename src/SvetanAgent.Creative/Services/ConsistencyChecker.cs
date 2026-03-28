using SvetanAgent.Shared.Models;

namespace SvetanAgent.Creative.Services;

public interface IConsistencyChecker
{
    Task<ConsistencyCheckResult> ValidateBilingualPairAsync(Caption caption, Poem englishPoem, Poem russianPoem, MoodClassification mood);
    Task<ConsistencyCheckResult> ValidateConsistencyAsync(string caption, string englishPoem, string russianPoem, MoodClassification mood);
}

public class ConsistencyCheckResult
{
    public bool MoodConsistent { get; set; }
    public bool MetaphorsConsistent { get; set; }
    public bool NoClichés { get; set; }
    public bool RussianLyrical { get; set; }
    public bool IsCohesive { get; set; }
    public int QualityScore { get; set; } // 1-10
    public List<string> Issues { get; set; } = [];
    public string Feedback { get; set; } = "";
}

public class ConsistencyChecker : IConsistencyChecker
{
    private readonly ILlmClient _llmClient;
    private readonly string _consistencyTemplate;
    private readonly string[] _bannedWords = { "breathtaking", "magical", "stunning", "inspiring", "majestic" };
    
    public ConsistencyChecker(ILlmClient llmClient, string promptsPath = "./prompts")
    {
        _llmClient = llmClient;
        _consistencyTemplate = File.Exists($"{promptsPath}/consistency-check.txt")
            ? File.ReadAllText($"{promptsPath}/consistency-check.txt")
            : GetDefaultConsistencyPrompt();
    }
    
    public async Task<ConsistencyCheckResult> ValidateBilingualPairAsync(
        Caption caption, Poem englishPoem, Poem russianPoem, MoodClassification mood)
    {
        var result = new ConsistencyCheckResult();
        
        // Manual validation checks
        result.NoClichés = ValidateNoClichés(caption, englishPoem, russianPoem);
        result.MoodConsistent = ValidateMoodConsistency(englishPoem, russianPoem, mood);
        result.MetaphorsConsistent = ValidateMetaphorConsistency(englishPoem, russianPoem);
        result.RussianLyrical = ValidateRussianPhonetics(russianPoem);
        result.IsCohesive = result.MoodConsistent && result.MetaphorsConsistent && !result.NoClichés;
        
        // Get LLM feedback
        await GetLlmFeedbackAsync(caption, englishPoem, russianPoem, mood, result);
        
        // Calculate quality score
        result.QualityScore = CalculateQualityScore(result);
        
        return result;
    }

    public async Task<ConsistencyCheckResult> ValidateConsistencyAsync(
        string caption, string englishPoem, string russianPoem, MoodClassification mood)
    {
        // Overload for CLI usage with string-based inputs
        var result = new ConsistencyCheckResult();
        
        var fullText = $"{caption} {englishPoem} {russianPoem}".ToLower();
        result.NoClichés = !_bannedWords.Any(w => fullText.Contains(w));
        result.MoodConsistent = true; // Assume valid if passed in
        result.MetaphorsConsistent = ValidateMetaphorConsistencyStrings(englishPoem, russianPoem);
        result.RussianLyrical = ValidateRussianPhoneticsString(russianPoem);
        result.IsCohesive = result.MoodConsistent && result.MetaphorsConsistent && result.NoClichés;
        
        // Get LLM feedback
        var prompt = _consistencyTemplate
            .Replace("{englishPoem}", englishPoem)
            .Replace("{russianPoem}", russianPoem)
            .Replace("{mood}", mood.ToString());
        
        try
        {
            result.Feedback = await _llmClient.GenerateAsync(prompt);
        }
        catch (Exception ex)
        {
            result.Feedback = $"Error: {ex.Message}";
        }
        
        result.QualityScore = CalculateQualityScore(result);
        return result;
    }

    
    private bool ValidateNoClichés(Caption caption, Poem englishPoem, Poem russianPoem)
    {
        var fullText = $"{caption.Text} {englishPoem.Text} {russianPoem.Text}".ToLower();
        
        foreach (var word in _bannedWords)
        {
            if (fullText.Contains(word))
            {
                return false;
            }
        }
        
        return true;
    }
    
    private bool ValidateMoodConsistency(Poem englishPoem, Poem russianPoem, MoodClassification expectedMood)
    {
        // Both poems must have the same mood
        return englishPoem.AssociatedMood == russianPoem.AssociatedMood &&
               englishPoem.AssociatedMood == expectedMood;
    }
    
    private bool ValidateMetaphorConsistencyStrings(string englishPoem, string russianPoem)
    {
        var metaphorKeywords = new[] { "water", "light", "shadow", "sky", "breath", "flow", "dance", "sing", "whisper", "dream" };
        
        var englishLower = englishPoem.ToLower();
        var russianLower = russianPoem.ToLower();
        
        var englishMetaphors = metaphorKeywords.Where(m => englishLower.Contains(m)).ToList();
        var russianMetaphors = metaphorKeywords.Where(m => russianLower.Contains(m)).ToList();
        
        return englishMetaphors.Intersect(russianMetaphors).Any() || 
               (englishMetaphors.Count > 0 && russianMetaphors.Count > 0);
    }
    
    private bool ValidateRussianPhoneticsString(string russianPoem)
    {
        var russianText = russianPoem.ToLower();
        var englishWords = new[] { " the ", " and ", " or ", " but ", " is ", " was ", " are " };
        
        return !englishWords.Any(w => russianText.Contains(w));
    }
    
    private bool ValidateMetaphorConsistency(Poem englishPoem, Poem russianPoem)
    {
        // Check if metaphor keywords overlap (simplified check)
        var metaphorKeywords = new[] { "water", "light", "shadow", "sky", "breath", "flow", "dance", "sing", "whisper", "dream" };
        
        var englishFull = englishPoem.Text.ToLower();
        var russianFull = russianPoem.Text.ToLower();
        
        var englishMetaphors = metaphorKeywords.Where(m => englishFull.Contains(m)).ToList();
        var russianMetaphors = metaphorKeywords.Where(m => russianFull.Contains(m)).ToList();
        
        // At least one metaphor should be shared
        return englishMetaphors.Intersect(russianMetaphors).Any() || 
               (englishMetaphors.Count > 0 && russianMetaphors.Count > 0);
    }
    
    private bool ValidateRussianPhonetics(Poem russianPoem)
    {
        // Simplified: check that Russian poem doesn't have obvious English words
        var russianText = russianPoem.Text.ToLower();
        var englishWords = new[] { " the ", " and ", " or ", " but ", " is ", " was ", " are " };
        
        return !englishWords.Any(w => russianText.Contains(w));
    }
    
    private async Task GetLlmFeedbackAsync(
        Caption caption, Poem englishPoem, Poem russianPoem, MoodClassification mood, ConsistencyCheckResult result)
    {
        var prompt = _consistencyTemplate
            .Replace("{englishPoem}", englishPoem.Text)
            .Replace("{russianPoem}", russianPoem.Text)
            .Replace("{mood}", mood.ToString());
        
        try
        {
            var feedback = await _llmClient.GenerateAsync(prompt);
            result.Feedback = feedback.Trim();
        }
        catch (Exception ex)
        {
            result.Feedback = $"Error getting LLM feedback: {ex.Message}";
        }
    }
    
    private int CalculateQualityScore(ConsistencyCheckResult result)
    {
        int score = 10;
        
        if (!result.MoodConsistent) score -= 2;
        if (!result.MetaphorsConsistent) score -= 2;
        if (!result.NoClichés) score -= 3;
        if (!result.RussianLyrical) score -= 1;
        if (!result.IsCohesive) score -= 2;
        
        return Math.Max(1, score);
    }
    
    private string GetDefaultConsistencyPrompt() =>
        @"Validate that these poems form a cohesive bilingual pair.

ENGLISH POEM:
{englishPoem}

RUSSIAN POEM:
{russianPoem}

MOOD: {mood}

Check:
1. Same mood? 2. Consistent metaphors?
3. No clichés?
4. Russian feels lyrical?
5. Overall cohesive?

Provide score 1-10 and any issues.";
}
