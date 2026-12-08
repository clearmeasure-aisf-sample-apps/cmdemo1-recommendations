namespace ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;

/// <summary>Maps recommendation list data to a display status.</summary>
public static class RecommendationLibraryGroupsLogic
{
    /// <summary>Resolves the library list status from pillar groups.</summary>
    public static RecommendationLibraryGroupStatus ResolveStatus(IReadOnlyList<PillarGroup>? groups) =>
        groups is null
            ? RecommendationLibraryGroupStatus.Loading
            : groups.Count == 0
                ? RecommendationLibraryGroupStatus.Empty
                : RecommendationLibraryGroupStatus.Ready;
}
