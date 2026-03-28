namespace SvetanAgent.Shared.Models;

public enum Mood
{
    Unknown = 0,
    Alpine = 1,
    Tropical = 2,
    Caribbean = 3,
    Desert = 4,
    Rainforest = 5,
    Highland = 6,
    Coastal = 7,
    Urban = 8
}

public class MoodClassification
{
    public required Mood PrimaryMood { get; set; }
    public List<Mood> SecondaryMoods { get; set; } = [];
    public double Confidence { get; set; }
    public string? Reasoning { get; set; }
    public DateTime ClassifiedAt { get; set; } = DateTime.UtcNow;

    public static string GetMoodDescription(Mood mood) =>
        mood switch
        {
            Mood.Alpine => "Crisp, elevated, serene, stark",
            Mood.Tropical => "Warm, lush, breathing, alive",
            Mood.Caribbean => "Luminous, gentle, turquoise, dreaming",
            Mood.Desert => "Ancient, warm, expansive, eternal",
            Mood.Rainforest => "Alive, misty, green, whispering, intimate",
            Mood.Highland => "Sacred, thin air, timeless, isolated",
            Mood.Coastal => "Drifting, open, horizon-soft, free",
            Mood.Urban => "Human scale, history, geometry, witness",
            _ => "Unknown mood"
        };
}
