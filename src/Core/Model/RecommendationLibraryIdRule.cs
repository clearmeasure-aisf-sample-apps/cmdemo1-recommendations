using System.Text.RegularExpressions;

namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>Validates library identifiers (spec section 6.3: P{n}-{nnn}).</summary>
public static partial class RecommendationLibraryIdRule
{
    private const string FormatMessage = "Library ID must match the pattern P1-001 (pillar number and sequence).";

    /// <summary>Returns a validation message when the id is missing or malformed; otherwise null.</summary>
    public static string? Validate(string? libraryId)
    {
        if (string.IsNullOrWhiteSpace(libraryId))
        {
            return "'LibraryId' must not be empty.";
        }

        var trimmed = libraryId.Trim();
        if (trimmed.Length > Recommendation.LibraryIdMaxLength)
        {
            return $"'LibraryId' must be at most {Recommendation.LibraryIdMaxLength} characters.";
        }

        return LibraryIdPattern().IsMatch(trimmed) ? null : FormatMessage;
    }

    [GeneratedRegex(@"^P[1-5]-\d{3}$", RegexOptions.CultureInvariant)]
    private static partial Regex LibraryIdPattern();
}
