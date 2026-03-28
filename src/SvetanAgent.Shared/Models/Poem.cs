namespace SvetanAgent.Shared.Models;

public enum PoemLanguage
{
    English,
    Russian
}

public class Poem
{
    public required PoemLanguage Language { get; set; }
    public required string Text { get; set; }
    public required MoodClassification AssociatedMood { get; set; }
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    
    public (bool IsValid, string ErrorMessage) Validate()
    {
        var lines = Text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        
        // Must be exactly 4 lines
        if (lines.Length != 4)
            return (false, $"Poem must have exactly 4 lines, got {lines.Length}");
        
        // Check for banned clichés
        var bannedWords = new[] { "breathtaking", "magical", "stunning", "inspiring", "majestic" };
        var lowerText = Text.ToLower();
        if (bannedWords.Any(w => lowerText.Contains(w)))
            return (false, "Poem contains banned clichés");
        
        // Check for line repetition
        var uniqueLines = new HashSet<string>(lines, StringComparer.OrdinalIgnoreCase);
        if (uniqueLines.Count < lines.Length)
            return (false, "Poem has duplicate lines");
        
        return (true, "");
    }
    
    public List<int> CountSyllablesPerLine()
    {
        var lines = Text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        return lines.Select(CountSyllablesInLine).ToList();
    }
    
    private int CountSyllablesInLine(string line)
    {
        var vowels = "aeiouueyopаeиoяюo";
        int count = 0;
        bool inVowelGroup = false;
        
        foreach (char c in line.ToLower())
        {
            if (vowels.Contains(c))
            {
                if (!inVowelGroup)
                {
                    count++;
                    inVowelGroup = true;
                }
            }
            else
            {
                inVowelGroup = false;
            }
        }
        
        return Math.Max(1, count);
    }
}

