using SvetanAgent.Shared.Models;

namespace SvetanAgent.Tests.Unit.Models;

public class MoodClassificationTests
{
    [Fact]
    public void MoodClassification_HasAllMoods()
    {
        var moods = Enum.GetValues(typeof(MoodClassification));
        Assert.NotEmpty(moods);
    }

    [Theory]
    [InlineData(MoodClassification.Alpine)]
    [InlineData(MoodClassification.Tropical)]
    [InlineData(MoodClassification.Caribbean)]
    [InlineData(MoodClassification.Desert)]
    [InlineData(MoodClassification.Rainforest)]
    [InlineData(MoodClassification.Highland)]
    [InlineData(MoodClassification.Coastal)]
    [InlineData(MoodClassification.Urban)]
    public void MoodClassification_CanCreateAllMoods(MoodClassification mood)
    {
        Assert.NotEqual(0, (int)mood);
    }

    [Fact]
    public void GetMoodDescription_Alpine_ReturnsDescription()
    {
        var description = MoodClassification.Alpine.GetDescription();
        Assert.NotNull(description);
        Assert.NotEmpty(description);
    }

    [Fact]
    public void GetMoodDescription_Tropical_ReturnsDescription()
    {
        var description = MoodClassification.Tropical.GetDescription();
        Assert.NotNull(description);
        Assert.NotEmpty(description);
    }
}

