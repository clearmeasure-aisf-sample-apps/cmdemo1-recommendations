namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>Editable recommendation library fields shared by create and update.</summary>
public record RecommendationLibraryItemContent(
    string Title,
    string? Body = null,
    string? DefaultPriority = null,
    bool Active = true);
