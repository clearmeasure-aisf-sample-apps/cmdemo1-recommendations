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
    public static string? ValidateForCreate(
        string libraryId,
        string pillar,
        RecommendationLibraryItemContent content) =>
        RecommendationLibraryIdRule.Validate(libraryId) ??
        Required(pillar, Recommendation.PillarMaxLength, "Pillar") ??
        ValidateEditableFields(content);

    public static string? ValidateForUpdate(RecommendationLibraryItemContent content) =>
        ValidateEditableFields(content);

    private static string? ValidateEditableFields(RecommendationLibraryItemContent content) =>
        Required(content.Title, Recommendation.TitleMaxLength, "Title") ??
        TooLong(content.Body, Recommendation.BodyMaxLength, "Body") ??
        TooLong(content.DefaultPriority, Recommendation.DefaultPriorityMaxLength, "DefaultPriority");

    private static string? Required(string value, int maxLength, string fieldName) =>
        string.IsNullOrWhiteSpace(value) ? $"'{fieldName}' must not be empty." : TooLong(value, maxLength, fieldName);

    private static string? TooLong(string? value, int maxLength, string fieldName) =>
        value is not null && value.Trim().Length > maxLength
            ? $"'{fieldName}' must be at most {maxLength} characters."
            : null;
}
