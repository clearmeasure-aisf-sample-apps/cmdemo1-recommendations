using ClearMeasure.Bootcamp.Core.Queries;

namespace ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;

/// <summary>Groups library items by pillar with reference labels.</summary>
public static class RecommendationLibraryListGrouper
{
    /// <summary>Builds pillar groups ordered by display label.</summary>
    public static List<PillarGroup> GroupByPillar(Recommendation[] items, ReferenceListItem[] pillarRows)
    {
        var pillars = pillarRows.ToDictionary(row => row.ItemKey, row => row.DisplayLabel);
        return items
            .GroupBy(item => item.Pillar, StringComparer.OrdinalIgnoreCase)
            .OrderBy(group => pillars.GetValueOrDefault(group.Key, group.Key), StringComparer.OrdinalIgnoreCase)
            .Select(group => new PillarGroup(
                group.Key,
                pillars.GetValueOrDefault(group.Key, group.Key),
                group.OrderBy(item => item.LibraryId, StringComparer.OrdinalIgnoreCase).ToArray()))
            .ToList();
    }
}
