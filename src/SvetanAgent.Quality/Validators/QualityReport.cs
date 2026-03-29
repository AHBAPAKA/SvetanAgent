using SvetanAgent.Config.Constants;
using SvetanAgent.Shared.Models;

namespace SvetanAgent.Quality.Validators;

public record QualityIssue(string Category, string Message, bool IsCritical);

public record QualityReport(
    bool Passed,
    double Score,                    // 0.0 – 10.0
    string Grade,                    // Excellent / Good / Acceptable / Needs Work
    List<QualityIssue> Issues,
    string Summary
)
{
    public static string ScoreToGrade(double score) => score switch
    {
        >= StyleGuideConstants.QualityScoreExcellent => "Excellent",
        >= StyleGuideConstants.QualityScoreGood      => "Good",
        >= StyleGuideConstants.QualityScoreMinimum   => "Acceptable",
        _                                            => "Needs Work"
    };
}
