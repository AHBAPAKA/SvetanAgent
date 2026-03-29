namespace SvetanAgent.Config.Constants;

public static class StyleGuideConstants
{
    public static readonly string[] BannedClichés =
    [
        "breathtaking", "magical", "stunning", "inspiring", "majestic",
        "beautiful", "gorgeous", "amazing", "incredible", "wonderful",
        "spectacular", "phenomenal", "extraordinary", "unbelievable", "fabulous"
    ];

    public static readonly string[] SoftVerbsEnglish =
    [
        "drift", "whisper", "breathe", "rise", "reflect",
        "settle", "rest", "hold", "meet", "spill",
        "scatter", "bloom", "dissolve", "glow", "linger"
    ];

    public static readonly string[] LyricalVerbsRussian =
    [
        "носить", "дышать", "светить", "звучать", "таять",
        "скользить", "молчать", "держать", "течь", "гореть",
        "растворяться", "подниматься", "шептать", "цвести", "отражать"
    ];

    public static readonly string[] SharedMetaphorKeywords =
    [
        "water", "light", "shadow", "sky", "breath",
        "flow", "dance", "sing", "whisper", "dream",
        "silence", "horizon", "stone", "mist", "gold"
    ];

    public static readonly string[] LiteralDescriptionPhrases =
    [
        "photo of", "picture of", "image of", "shot of",
        "taken at", "located in", "this is", "you can see",
        "the camera", "the lens", "i took"
    ];

    // Caption rules
    public const int CaptionMinWords = 4;
    public const int CaptionMaxWords = 8;

    // Poem rules
    public const int PoemLineCount = 4;
    public const int PoemMinSyllablesPerLine = 6;
    public const int PoemMaxSyllablesPerLine = 14;

    // Quality score thresholds (out of 10)
    public const double QualityScoreMinimum = 6.0;
    public const double QualityScoreGood = 8.0;
    public const double QualityScoreExcellent = 9.0;
}
