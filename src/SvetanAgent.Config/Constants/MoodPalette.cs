using SvetanAgent.Shared.Models;

namespace SvetanAgent.Config.Constants;

public record MoodProfile(
    string Description,
    string[] Verbs,
    string[] Colors,
    string[] Examples,
    string[] DominantColorHints  // For mood auto-detection
);

public static class MoodPalette
{
    public static readonly Dictionary<MoodClassification, MoodProfile> Profiles = new()
    {
        [MoodClassification.Alpine] = new MoodProfile(
            Description: "Crisp, elevated, serene, stark",
            Verbs: ["breathe", "pierce", "climb", "rest", "stand"],
            Colors: ["silver", "blue", "white", "grey"],
            Examples: ["Switzerland", "Norway", "Rockies", "Colorado peaks"],
            DominantColorHints: ["#C0C0C0", "#87CEEB", "#FFFFFF", "#708090"]  // silver, sky blue, white, slate grey
        ),
        [MoodClassification.Tropical] = new MoodProfile(
            Description: "Warm, lush, breathing, alive",
            Verbs: ["breathe", "drift", "whisper", "bloom", "pulse"],
            Colors: ["emerald", "golden", "turquoise", "verdant"],
            Examples: ["Costa Rica", "Caribbean", "islands"],
            DominantColorHints: ["#50C878", "#FFD700", "#40E0D0", "#228B22"]  // emerald, gold, turquoise, forest green
        ),
        [MoodClassification.Caribbean] = new MoodProfile(
            Description: "Luminous, gentle, turquoise, dreaming",
            Verbs: ["drift", "reflect", "glow", "float", "shimmer"],
            Colors: ["turquoise", "coral", "pearl", "soft gold"],
            Examples: ["Islands", "lagoons", "reefs"],
            DominantColorHints: ["#00CED1", "#FF7F50", "#F5F5DC", "#F0E68C"]  // dark turquoise, coral, beige, khaki
        ),
        [MoodClassification.Desert] = new MoodProfile(
            Description: "Ancient, warm, expansive, eternal",
            Verbs: ["glow", "endure", "scatter", "settle", "burn"],
            Colors: ["gold", "amber", "rust", "deep orange", "shadow"],
            Examples: ["Sahara", "Southwest", "Middle East"],
            DominantColorHints: ["#FFD700", "#FFBF00", "#B7410E", "#FF8C00"]  // gold, amber, rust, dark orange
        ),
        [MoodClassification.Rainforest] = new MoodProfile(
            Description: "Alive, misty, green, whispering, intimate",
            Verbs: ["whisper", "breathe", "drip", "hover", "shelter"],
            Colors: ["deep green", "mist-grey", "shadow", "moss"],
            Examples: ["Peru", "Amazon", "Costa Rica jungles"],
            DominantColorHints: ["#006400", "#556B2F", "#8FBC8F", "#2E8B57"]  // dark green, olive, sea green
        ),
        [MoodClassification.Highland] = new MoodProfile(
            Description: "Sacred, thin air, timeless, isolated",
            Verbs: ["breathe thin", "rest", "echo", "hold", "endure"],
            Colors: ["deep indigo", "gold light", "shadow", "clay"],
            Examples: ["Peru", "Bolivia", "Andes", "high altitude"],
            DominantColorHints: ["#4B0082", "#8B7355", "#696969", "#A0522D"]  // indigo, tan, dim grey, sienna
        ),
        [MoodClassification.Coastal] = new MoodProfile(
            Description: "Drifting, open, horizon-soft, free",
            Verbs: ["drift", "recede", "call", "meet", "open"],
            Colors: ["blue", "grey", "cream", "bronze"],
            Examples: ["Cliffs", "beaches", "harbors", "horizons"],
            DominantColorHints: ["#1E90FF", "#A9A9A9", "#FFFDD0", "#CD7F32"]  // dodger blue, dark grey, cream, bronze
        ),
        [MoodClassification.Urban] = new MoodProfile(
            Description: "Human scale, history, geometry, witness",
            Verbs: ["stand", "hold", "frame", "echo", "witness"],
            Colors: ["stone", "shadow", "light through glass"],
            Examples: ["Architecture", "cities", "passages"],
            DominantColorHints: ["#808080", "#A9A9A9", "#696969", "#D3D3D3"]  // grey tones
        )
    };

    public static MoodProfile Get(MoodClassification mood) =>
        Profiles.TryGetValue(mood, out var profile) ? profile : Profiles[MoodClassification.Alpine];
}
