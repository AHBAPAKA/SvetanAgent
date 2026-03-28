namespace SvetanAgent.Shared.Models;

public class Caption
{
    public required string Text { get; set; }
    public required Mood AssociatedMood { get; set; }
    public int WordCount { get; set; }
    public bool IsValid { get; set; }
    public List<string> ValidationIssues { get; set; } = [];
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    
    public Caption()
    {
    }
    
    public Caption(string text, Mood mood)
    {
        Text = text;
        AssociatedMood = mood;
        WordCount = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }
    
    public bool Validate()
    {
        ValidationIssues.Clear();
        IsValid = true;
        
        // Must be single line
        if (Text.Contains('\n'))
        {
            ValidationIssues.Add("Caption must be single line");
            IsValid = false;
        }
        
        // Must be 4-8 words
        if (WordCount < 4 || WordCount > 8)
        {
            ValidationIssues.Add($"Caption must be 4–8 words, got {WordCount}");
            IsValid = false;
        }
        
        // Check for banned clichés
        var bannedWords = new[] { "breathtaking", "magical", "stunning", "inspiring", "majestic" };
        if (bannedWords.Any(w => Text.ToLower().Contains(w)))
        {
            ValidationIssues.Add("Caption contains banned clichés");
            IsValid = false;
        }
        
        return IsValid;
    }
}
