namespace SvetanAgent.Shared.Models;

public enum MoodClassification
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

public static class MoodClassificationExtensions
{
    public static string GetDescription(this MoodClassification mood) =>
        mood switch
        {
            MoodClassification.Alpine => "Crisp, elevated, serene, stark",
            MoodClassification.Tropical => "Warm, lush, breathing, alive",
            MoodClassification.Caribbean => "Luminous, gentle, turquoise, dreaming",
            MoodClassification.Desert => "Ancient, warm, expansive, eternal",
            MoodClassification.Rainforest => "Alive, misty, green, whispering, intimate",
            MoodClassification.Highland => "Sacred, thin air, timeless, isolated",
            MoodClassification.Coastal => "Drifting, open, horizon-soft, free",
            MoodClassification.Urban => "Human scale, history, geometry, witness",
            _ => "Unknown mood"
        };
}

