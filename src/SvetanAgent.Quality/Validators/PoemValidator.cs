using SvetanAgent.Config.Constants;
using SvetanAgent.Shared.Models;

namespace SvetanAgent.Quality.Validators;

public interface IPoemValidator
{
    QualityReport Validate(Poem poem);
}

public class PoemValidator : IPoemValidator
{
    public QualityReport Validate(Poem poem)
    {
        var issues = new List<QualityIssue>();
        double score = 10.0;

        var lines = poem.Text
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Trim())
            .Where(l => l.Length > 0)
            .ToArray();

        // Line count
        if (lines.Length != StyleGuideConstants.PoemLineCount)
        {
            issues.Add(new QualityIssue("Structure",
                $"Poem must have exactly {StyleGuideConstants.PoemLineCount} lines, got {lines.Length}",
                IsCritical: true));
            score -= 3.0;
        }

        // Banned clichés
        var lowerText = poem.Text.ToLower();
        var foundClichés = StyleGuideConstants.BannedClichés.Where(w => lowerText.Contains(w)).ToList();
        if (foundClichés.Count > 0)
        {
            issues.Add(new QualityIssue("Style",
                $"Poem contains banned clichés: {string.Join(", ", foundClichés)}",
                IsCritical: true));
            score -= 3.0;
        }

        // Duplicate lines
        var uniqueLines = new HashSet<string>(lines, StringComparer.OrdinalIgnoreCase);
        if (uniqueLines.Count < lines.Length)
        {
            issues.Add(new QualityIssue("Structure", "Poem has duplicate lines", IsCritical: true));
            score -= 2.0;
        }

        // Literal description
        var foundLiteral = StyleGuideConstants.LiteralDescriptionPhrases.Where(p => lowerText.Contains(p)).ToList();
        if (foundLiteral.Count > 0)
        {
            issues.Add(new QualityIssue("Style",
                $"Poem uses literal description: \"{foundLiteral.First()}\"",
                IsCritical: false));
            score -= 1.5;
        }

        // Syllable range check (only when we have the right number of lines)
        if (lines.Length == StyleGuideConstants.PoemLineCount)
        {
            var syllableCounts = poem.CountSyllablesPerLine();
            for (int i = 0; i < syllableCounts.Count; i++)
            {
                var s = syllableCounts[i];
                if (s < StyleGuideConstants.PoemMinSyllablesPerLine || s > StyleGuideConstants.PoemMaxSyllablesPerLine)
                {
                    issues.Add(new QualityIssue("Rhythm",
                        $"Line {i + 1} has {s} syllables (expected {StyleGuideConstants.PoemMinSyllablesPerLine}–{StyleGuideConstants.PoemMaxSyllablesPerLine})",
                        IsCritical: false));
                    score -= 0.5;
                }
            }
        }

        // Russian-specific: should not contain English filler words
        if (poem.Language == PoemLanguage.Russian)
        {
            var englishFillers = new[] { " the ", " and ", " or ", " but ", " is ", " was ", " are " };
            if (englishFillers.Any(w => (" " + lowerText + " ").Contains(w)))
            {
                issues.Add(new QualityIssue("Language",
                    "Russian poem appears to contain English words",
                    IsCritical: false));
                score -= 1.0;
            }
        }

        score = Math.Max(0, score);
        var passed = score >= StyleGuideConstants.QualityScoreMinimum && !issues.Any(i => i.IsCritical);
        var grade = QualityReport.ScoreToGrade(score);
        var lang = poem.Language.ToString();
        var summary = passed
            ? $"{lang} poem passes quality check ({grade}, {score:F1}/10)"
            : $"{lang} poem needs revision ({grade}, {score:F1}/10)";

        return new QualityReport(passed, score, grade, issues, summary);
    }
}
