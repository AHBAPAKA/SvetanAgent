using SvetanAgent.Config.Constants;
using SvetanAgent.Shared.Models;

namespace SvetanAgent.Quality.Validators;

public interface ICaptionValidator
{
    QualityReport Validate(Caption caption);
}

public class CaptionValidator : ICaptionValidator
{
    public QualityReport Validate(Caption caption)
    {
        var issues = new List<QualityIssue>();
        double score = 10.0;

        var text = caption.Text.Trim();
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        // Word count
        if (words.Length < StyleGuideConstants.CaptionMinWords || words.Length > StyleGuideConstants.CaptionMaxWords)
        {
            issues.Add(new QualityIssue("Structure",
                $"Caption must be {StyleGuideConstants.CaptionMinWords}–{StyleGuideConstants.CaptionMaxWords} words, got {words.Length}",
                IsCritical: true));
            score -= 3.0;
        }

        // Single line
        if (text.Contains('\n'))
        {
            issues.Add(new QualityIssue("Structure", "Caption must be a single line", IsCritical: true));
            score -= 2.0;
        }

        // Banned clichés
        var lowerText = text.ToLower();
        var foundClichés = StyleGuideConstants.BannedClichés.Where(w => lowerText.Contains(w)).ToList();
        if (foundClichés.Count > 0)
        {
            issues.Add(new QualityIssue("Style",
                $"Caption contains banned clichés: {string.Join(", ", foundClichés)}",
                IsCritical: true));
            score -= 3.0;
        }

        // Literal description check
        var foundLiteral = StyleGuideConstants.LiteralDescriptionPhrases.Where(p => lowerText.Contains(p)).ToList();
        if (foundLiteral.Count > 0)
        {
            issues.Add(new QualityIssue("Style",
                $"Caption uses literal description: \"{foundLiteral.First()}\"",
                IsCritical: false));
            score -= 2.0;
        }

        // Should not end with punctuation (per style guide)
        if (text.EndsWith('.') || text.EndsWith('!') || text.EndsWith('?'))
        {
            issues.Add(new QualityIssue("Style", "Caption should not end with punctuation", IsCritical: false));
            score -= 0.5;
        }

        score = Math.Max(0, score);
        var passed = score >= StyleGuideConstants.QualityScoreMinimum && !issues.Any(i => i.IsCritical);
        var grade = QualityReport.ScoreToGrade(score);
        var summary = passed
            ? $"Caption passes quality check ({grade}, {score:F1}/10)"
            : $"Caption needs revision ({grade}, {score:F1}/10): {issues.FirstOrDefault(i => i.IsCritical)?.Message}";

        return new QualityReport(passed, score, grade, issues, summary);
    }
}
