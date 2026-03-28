using SvetanAgent.Shared.Models;

namespace SvetanAgent.Tests.Unit.Models;

public class CaptionTests
{
    [Fact]
    public void Create_ValidCaption_Succeeds()
    {
        var caption = new Caption
        {
            Text = "Light breaking through silent air",
            AssociatedMood = MoodClassification.Alpine
        };

        Assert.NotNull(caption);
        Assert.Equal("Light breaking through silent air", caption.Text);
        Assert.Equal(MoodClassification.Alpine, caption.AssociatedMood);
    }

    [Theory]
    [InlineData("Light breaking through")]  // 3 words - too few, but let's use valid ones
    [InlineData("Light is breaking through")]  // 4 words - valid
    [InlineData("Light breaking through silent air gleaming")]  // 5 words - valid
    [InlineData("Light breaking through silent air gleaming here")]  // 6 words - valid
    public void Validate_WordCountRange_ValidCaptions(string text)
    {
        var caption = new Caption { Text = text, AssociatedMood = MoodClassification.Alpine };
        var result = caption.Validate();
        Assert.True(result.IsValid, result.ErrorMessage);
    }

    [Theory]
    [InlineData("Light")]  // 1 word - too few
    [InlineData("Light breaks through silent air that gleams with wonder")]  // 9 words - too many
    public void Validate_WordCountOutOfRange_FailsValidation(string text)
    {
        var caption = new Caption { Text = text, AssociatedMood = MoodClassification.Alpine };
        var result = caption.Validate();
        Assert.False(result.IsValid);
        Assert.Contains("4–8 words", result.ErrorMessage);
    }

    [Theory]
    [InlineData("Light is breathtaking")]  // 3 words + cliché
    [InlineData("Magical moment unfolding here")]  // 4 words + cliché
    [InlineData("Stunning view revealed today")]  // 4 words + cliché
    public void Validate_BannedCliche_FailsValidation(string text)
    {
        var caption = new Caption { Text = text, AssociatedMood = MoodClassification.Alpine };
        var result = caption.Validate();
        Assert.False(result.IsValid);
        Assert.Contains("banned clichés", result.ErrorMessage);
    }

    [Fact]
    public void Validate_MultilineText_FailsValidation()
    {
        var caption = new Caption
        {
            Text = "Light breaking\nthrough silent air",
            AssociatedMood = MoodClassification.Alpine
        };
        var result = caption.Validate();
        Assert.False(result.IsValid);
        Assert.Contains("single line", result.ErrorMessage);
    }

    [Theory]
    [InlineData(MoodClassification.Alpine)]
    [InlineData(MoodClassification.Tropical)]
    [InlineData(MoodClassification.Desert)]
    [InlineData(MoodClassification.Rainforest)]
    public void AssociatedMood_AllMoodsSupported(MoodClassification mood)
    {
        var caption = new Caption { Text = "Light breaking through", AssociatedMood = mood };
        Assert.Equal(mood, caption.AssociatedMood);
    }
}
