namespace SvetanAgent.Shared.Models;

public enum Language
{
    English,
    Russian
}

public class Poem
{
    public required Language Language { get; set; }
    public required string[] Lines { get; set; }
    public required Mood AssociatedMood { get; set; }
    public bool IsValid { get; set; }
    public List<string> ValidationIssues { get; set; } = [];
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    
    public Poem()
    {
        Lines = [];
    }
    
    public Poem(Language language, string[] lines, Mood mood)
    {
        Language = language;
        Lines = lines;
        AssociatedMood = mood;
    }
    
    public string GetFullPoem() => string.Join("\n", Lines);
    
    public int GetSyllableCount(string line)
    {
        // Simplified approximation: count vowel groups
        var vowels = "aeiouуеиоя";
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
    
    public bool Validate()
    {
        ValidationIssues.Clear();
        IsValid = true;
        
        // Must be exactly 4 lines
        if (Lines.Length != 4)
        {
            ValidationIssues.Add($"Poem must have 4 lines, got {Lines.Length}");
            IsValid = false;
        }
        
        // Check for banned clichés
        var bannedWords = new[] { "breathtaking", "magical", "stunning", "inspiring", "majestic" };
        var fullPoem = GetFullPoem().ToLower();
        if (bannedWords.Any(w => fullPoem.Contains(w)))
        {
            ValidationIssues.Add("Poem contains banned clichés");
            IsValid = false;
        }
        
        // Check for line repetition
        var uniqueLines = new HashSet<string>(Lines, StringComparer.OrdinalIgnoreCase);
        if (uniqueLines.Count < Lines.Length)
        {
            ValidationIssues.Add("Poem has repeated lines");
            IsValid = false;
        }
        
        // Warn if syllable count is off (8-12 per line is ideal)
        var offByteLines = Lines.Where((line, idx) =>
        {
            var syllables = GetSyllableCount(line);
            return syllables < 6 || syllables > 14;
        }).ToList();
        
        if (offByteLines.Count > 0)
        {
            ValidationIssues.Add($"{offByteLines.Count} line(s) have unusual syllable count (aim for 8-12)");
        }
        
        return IsValid;
    }
}
