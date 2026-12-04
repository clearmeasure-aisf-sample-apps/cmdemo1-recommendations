using ClearMeasure.Bootcamp.Core.Model;

namespace ClearMeasure.Bootcamp.Core.Model.FieldRules;

/// <summary>
/// Shape (length and presence) rules for a recommendation's pillar, title and body. Stored-data rules
/// (duplicate detection) live on the commands; these rules run in the handler before any write. Each check
/// returns the first failing message or null when the field is valid.
/// </summary>
public static class RecommendationShapeRule
{
    /// <summary>Message when <see cref="Recommendation.Pillar"/> is missing.</summary>
    public const string PillarRequiredMessage = "'Pillar' must not be empty.";

    /// <summary>Message when <see cref="Recommendation.Title"/> is missing.</summary>
    public const string TitleRequiredMessage = "'Title' must not be empty.";

    /// <summary>Pillar shape error, or null when the pillar is present and within length.</summary>
    public static string? PillarError(string pillar) =>
        string.IsNullOrWhiteSpace(pillar)
            ? PillarRequiredMessage
            : TooLong(pillar, Recommendation.PillarMaxLength, "'Pillar'");

    /// <summary>Title shape error, or null when the title is present and within length.</summary>
    public static string? TitleError(string title) =>
        string.IsNullOrWhiteSpace(title)
            ? TitleRequiredMessage
            : TooLong(title, Recommendation.TitleMaxLength, "'Title'");

    /// <summary>Body shape error, or null when the body is within length (null/empty body is allowed).</summary>
    public static string? BodyError(string? body) =>
        body is { Length: var length } && length > Recommendation.BodyMaxLength
            ? $"'Body' must be at most {Recommendation.BodyMaxLength} characters."
            : null;

    /// <summary>
    /// Returns the first shape error across pillar, title and body, or null when all three pass.
    /// </summary>
    public static string? Validate(string pillar, string title, string? body) =>
        PillarError(pillar) ?? TitleError(title) ?? BodyError(body);

    private static string? TooLong(string value, int maxLength, string fieldName) =>
        value.Trim().Length > maxLength ? $"{fieldName} must be at most {maxLength} characters." : null;
}
