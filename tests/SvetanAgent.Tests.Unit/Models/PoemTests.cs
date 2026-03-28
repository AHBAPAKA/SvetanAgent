using SvetanAgent.Shared.Models;

namespace SvetanAgent.Tests.Unit.Models;

public class PoemTests
{
    private const string SampleEnglishPoem = @"Gold spills across the sleeping ridge
while mist rises to meet it—
two worlds breathing at the edge
of the same vast silence.";

    private const string SampleRussianPoem = @"Золото разливается по спящему хребту,
пока туман поднимается ему навстречу—
два мира дышат на краю
одной огромной тишины.";

    [Fact]
    public void Create_EnglishPoem_Succeeds()
    {
        var poem = new Poem
        {
            Text = SampleEnglishPoem,
            Language = PoemLanguage.English,
            AssociatedMood = MoodClassification.Alpine
        };

        Assert.NotNull(poem);
        Assert.Equal(PoemLanguage.English, poem.Language);
    }

    [Fact]
    public void Create_RussianPoem_Succeeds()
    {
        var poem = new Poem
        {
            Text = SampleRussianPoem,
            Language = PoemLanguage.Russian,
            AssociatedMood = MoodClassification.Alpine
        };

        Assert.NotNull(poem);
        Assert.Equal(PoemLanguage.Russian, poem.Language);
    }

    [Fact]
    public void Validate_FourLines_PassesValidation()
    {
        var poem = new Poem
        {
            Text = SampleEnglishPoem,
            Language = PoemLanguage.English,
            AssociatedMood = MoodClassification.Alpine
        };

        var result = poem.Validate();
        Assert.True(result.IsValid, result.ErrorMessage);
    }

    [Fact]
    public void Validate_ThreeLines_FailsValidation()
    {
        var poem = new Poem
        {
            Text = "Gold spills across the ridge\nwhile mist rises to meet it\ntwo worlds breathing at the edge",
            Language = PoemLanguage.English,
            AssociatedMood = MoodClassification.Alpine
        };

        var result = poem.Validate();
        Assert.False(result.IsValid);
        Assert.Contains("exactly 4 lines", result.ErrorMessage);
    }

    [Fact]
    public void Validate_FiveLines_FailsValidation()
    {
        var poem = new Poem
        {
            Text = "Line one\nLine two\nLine three\nLine four\nLine five",
            Language = PoemLanguage.English,
            AssociatedMood = MoodClassification.Alpine
        };

        var result = poem.Validate();
        Assert.False(result.IsValid);
        Assert.Contains("exactly 4 lines", result.ErrorMessage);
    }

    [Fact]
    public void Validate_DuplicateLines_FailsValidation()
    {
        var poem = new Poem
        {
            Text = "Gold spills across the ridge\nGold spills across the ridge\nwhile mist rises to meet it\nof the same vast silence",
            Language = PoemLanguage.English,
            AssociatedMood = MoodClassification.Alpine
        };

        var result = poem.Validate();
        Assert.False(result.IsValid);
        Assert.Contains("duplicate", result.ErrorMessage);
    }

    [Fact]
    public void Validate_BannedCliche_FailsValidation()
    {
        var poem = new Poem
        {
            Text = "This view is breathtaking\nwhile mist rises to meet it\ntwo worlds breathing at the edge\nof the same vast silence",
            Language = PoemLanguage.English,
            AssociatedMood = MoodClassification.Alpine
        };

        var result = poem.Validate();
        Assert.False(result.IsValid);
        Assert.Contains("banned cliché", result.ErrorMessage);
    }

    [Fact]
    public void CountSyllables_ValidEnglish_ReturnsApproximateCount()
    {
        var poem = new Poem
        {
            Text = SampleEnglishPoem,
            Language = PoemLanguage.English,
            AssociatedMood = MoodClassification.Alpine
        };

        var syllables = poem.CountSyllablesPerLine();
        Assert.NotEmpty(syllables);
        Assert.Equal(4, syllables.Count);
    }

    [Fact]
    public void CountSyllables_EmptyPoem_ReturnsEmptyList()
    {
        var poem = new Poem
        {
            Text = "",
            Language = PoemLanguage.English,
            AssociatedMood = MoodClassification.Alpine
        };

        var syllables = poem.CountSyllablesPerLine();
        Assert.Empty(syllables);
    }
}
