namespace SvetanAgent.Shared.Models;

public class Caption
{
    public required string Text { get; set; }
    public required MoodClassification AssociatedMood { get; set; }
    public int WordCount { get; set; }
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    
    public (bool IsValid, string ErrorMessage) Validate()
    {
        // Must be single line
        if (Text.Contains('\n'))
            return (false, "Caption must be single line");
        
        var wordCount = Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length;
        
        // Must be 4-8 words
        if (wordCount < 4 || wordCount > 8)
            return (false, $"Caption must be 4–8 words, got {wordCount}");
        
        // Check for banned clichés
        var bannedWords = new[] { "breathtaking", "magical", "stunning", "inspiring", "majestic" };
        if (bannedWords.Any(w => Text.ToLower().Contains(w)))
            return (false, "Caption contains banned clichés");
        
        return (true, "");
    }
}

