using ClearMeasure.Bootcamp.Core;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;

namespace ClearMeasure.Bootcamp.UI.Shared.Pages;

internal static class RecommendationLibraryListLoad
{
    internal static async Task<List<RecommendationLibrary.PillarGroup>> GroupByPillarAsync(IBus bus)
    {
        var pillars = (await bus.Send(new ReferenceListQuery(ReferenceListKeys.Pillar)))
            .ToDictionary(row => row.ItemKey, row => row.DisplayLabel);
        var items = await bus.Send(new RecommendationsQuery());
        return items
            .GroupBy(item => item.Pillar, StringComparer.OrdinalIgnoreCase)
            .OrderBy(group => pillars.GetValueOrDefault(group.Key, group.Key), StringComparer.OrdinalIgnoreCase)
            .Select(group => new RecommendationLibrary.PillarGroup(
                group.Key,
                pillars.GetValueOrDefault(group.Key, group.Key),
                group.OrderBy(item => item.LibraryId, StringComparer.OrdinalIgnoreCase).ToArray()))
            .ToList();
    }
}
