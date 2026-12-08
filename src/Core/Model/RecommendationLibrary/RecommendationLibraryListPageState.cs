namespace ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;

/// <summary>State for the recommendation library list page.</summary>
public sealed record RecommendationLibraryListPageState(
    bool Unavailable,
    bool CanEdit,
    List<PillarGroup>? Groups);
