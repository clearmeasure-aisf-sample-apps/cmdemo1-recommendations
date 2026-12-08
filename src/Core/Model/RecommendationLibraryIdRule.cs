using System.Text.RegularExpressions;

namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>Validates library identifiers (spec section 6.3: P{n}-{nnn}).</summary>
public static partial class RecommendationLibraryIdRule
{
    private const string FormatMessage = "Library ID must match the pattern P1-001 (pillar number and sequence).";

    /// <summary>Returns a validation message when the id is missing or malformed; otherwise null.</summary>
    public static string? Validate(string? libraryId) =>
        MissingMessage(libraryId) ?? LengthMessage(libraryId) ?? PatternMessage(libraryId);

    private static string? MissingMessage(string? libraryId) =>
        string.IsNullOrWhiteSpace(libraryId) ? "'LibraryId' must not be empty." : null;

    private static string? LengthMessage(string? libraryId)
    {
        if (libraryId is null)
        {
            return null;
        }

        return libraryId.Trim().Length > Recommendation.LibraryIdMaxLength
            ? $"'LibraryId' must be at most {Recommendation.LibraryIdMaxLength} characters."
            : null;
    }

    private static string? PatternMessage(string? libraryId)
    {
        if (libraryId is null)
        {
            return null;
        }

        return LibraryIdPattern().IsMatch(libraryId.Trim()) ? null : FormatMessage;
    }

    [GeneratedRegex(@"^P[1-5]-\d{3}$", RegexOptions.CultureInvariant)]
    private static partial Regex LibraryIdPattern();
}
