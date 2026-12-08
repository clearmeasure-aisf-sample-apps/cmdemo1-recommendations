using ClearMeasure.Bootcamp.UI.Shared.Components.RecommendationLibrary;

namespace ClearMeasure.Bootcamp.UI.Shared.Pages;

internal static class RecommendationLibraryGroupsLogic
{
    internal static RecommendationLibraryStatusPanel.LibraryLoadStatus ResolveStatus(
        IReadOnlyList<RecommendationLibrary.PillarGroup>? groups) =>
        groups is null
            ? RecommendationLibraryStatusPanel.LibraryLoadStatus.Loading
            : groups.Count == 0
                ? RecommendationLibraryStatusPanel.LibraryLoadStatus.Empty
                : RecommendationLibraryStatusPanel.LibraryLoadStatus.Ready;
}
