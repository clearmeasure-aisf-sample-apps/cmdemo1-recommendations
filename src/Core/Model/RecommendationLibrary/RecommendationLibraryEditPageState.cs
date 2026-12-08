namespace ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;

/// <summary>State for the library item edit form.</summary>
public sealed record RecommendationLibraryEditPageState(
    bool CanEdit,
    IReadOnlyList<RecommendationLibraryOption> PillarOptions,
    IReadOnlyList<RecommendationLibraryOption> PriorityOptions,
    RecommendationLibraryItemEditModel? Model);
