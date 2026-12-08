using ClearMeasure.Bootcamp.Core.Queries;

namespace ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;

/// <summary>Navigation rules after library save commands.</summary>
public static class RecommendationLibraryNavigationRules
{
    /// <summary>True when the app should navigate to the created item detail route.</summary>
    public static bool ShouldNavigateToCreatedItem(RecommendationResult result, bool isNew) =>
        isNew && HasCreatedItemId(result);

    /// <summary>True when the save result includes a new item id.</summary>
    public static bool HasCreatedItemId(RecommendationResult result) =>
        result is { Succeeded: true, Id: not null };
}
