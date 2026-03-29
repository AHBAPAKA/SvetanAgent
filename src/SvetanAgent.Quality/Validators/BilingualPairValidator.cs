using SvetanAgent.Config.Constants;
using SvetanAgent.Shared.Models;

namespace SvetanAgent.Quality.Validators;

public interface IBilingualPairValidator
{
    QualityReport ValidatePair(Caption caption, Poem englishPoem, Poem russianPoem, MoodClassification mood);
}

public class BilingualPairValidator : IBilingualPairValidator
{
    private readonly ICaptionValidator _captionValidator;
    private readonly IPoemValidator _poemValidator;

    public BilingualPairValidator(ICaptionValidator captionValidator, IPoemValidator poemValidator)
    {
        _captionValidator = captionValidator;
        _poemValidator = poemValidator;
    }

    public QualityReport ValidatePair(Caption caption, Poem englishPoem, Poem russianPoem, MoodClassification mood)
    {
        var issues = new List<QualityIssue>();
        double score = 10.0;

        // Validate individual components
        var captionReport = _captionValidator.Validate(caption);
        var englishReport = _poemValidator.Validate(englishPoem);
        var russianReport = _poemValidator.Validate(russianPoem);

        // Roll up component issues
        foreach (var issue in captionReport.Issues)
            issues.Add(issue with { Category = $"Caption/{issue.Category}" });
        foreach (var issue in englishReport.Issues)
            issues.Add(issue with { Category = $"English/{issue.Category}" });
        foreach (var issue in russianReport.Issues)
            issues.Add(issue with { Category = $"Russian/{issue.Category}" });

        // Metaphor consistency: check shared keywords appear in both poems
        var enLower = englishPoem.Text.ToLower();
        var ruLower = russianPoem.Text.ToLower();
        var sharedKeywords = StyleGuideConstants.SharedMetaphorKeywords;
        var enKeywords = sharedKeywords.Where(k => enLower.Contains(k)).ToHashSet();
        var overlap = enKeywords.Where(k => ruLower.Contains(k)).ToList();

        if (enKeywords.Count > 0 && overlap.Count == 0)
        {
            issues.Add(new QualityIssue("Consistency",
                "English and Russian poems share no metaphor keywords — may feel disconnected",
                IsCritical: false));
            score -= 1.5;
        }

        // Mood alignment: caption mood should match requested mood
        if (caption.AssociatedMood != mood)
        {
            issues.Add(new QualityIssue("Consistency",
                $"Caption mood ({caption.AssociatedMood}) doesn't match requested mood ({mood})",
                IsCritical: false));
            score -= 1.0;
        }

        // Deduct proportionally for component failures
        if (!captionReport.Passed) score -= (10.0 - captionReport.Score) * 0.3;
        if (!englishReport.Passed) score -= (10.0 - englishReport.Score) * 0.25;
        if (!russianReport.Passed) score -= (10.0 - russianReport.Score) * 0.25;

        score = Math.Max(0, Math.Min(10, score));
        var passed = score >= StyleGuideConstants.QualityScoreMinimum && !issues.Any(i => i.IsCritical);
        var grade = QualityReport.ScoreToGrade(score);
        var summary = passed
            ? $"Bilingual pair passes quality check ({grade}, {score:F1}/10)"
            : $"Bilingual pair needs revision ({grade}, {score:F1}/10) — {issues.Count} issue(s)";

        return new QualityReport(passed, score, grade, issues, summary);
    }
}
