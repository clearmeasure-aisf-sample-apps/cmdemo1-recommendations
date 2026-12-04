using ClearMeasure.Bootcamp.Core.Model;

namespace ClearMeasure.Bootcamp.Core.Model.FieldRules;

/// <summary>
/// Shape (length and presence) rules for a recommendation's pillar, title and body. Stored-data rules
/// (duplicate detection) live on the commands; these rules run in the handler before any write.
/// </summary>
public static class RecommendationShapeRule
{
    /// <summary>
    /// Returns the first shape error across pillar, title and body, or null when all three pass.
    /// </summary>
    public static string? Validate(string pillar, string title, string? body) =>
        Required(pillar, Recommendation.PillarMaxLength, "Pillar") ??
        Required(title, Recommendation.TitleMaxLength, "Title") ??
        TooLong(body, Recommendation.BodyMaxLength, "Body");

    private static string? Required(string value, int maxLength, string fieldName) =>
        string.IsNullOrWhiteSpace(value) ? $"'{fieldName}' must not be empty." : TooLong(value, maxLength, fieldName);

    private static string? TooLong(string? value, int maxLength, string fieldName) =>
        value is { Length: var length } && value.Trim().Length > maxLength
            ? $"'{fieldName}' must be at most {maxLength} characters."
            : null;
}
