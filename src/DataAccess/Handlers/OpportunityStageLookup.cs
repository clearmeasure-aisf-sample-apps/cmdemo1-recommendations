using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>Loads opportunity stage labels and semantics.</summary>
internal static class OpportunityStageLookup
{
    internal static async Task<IReadOnlyDictionary<string, StageRow>> LoadAsync(
        DataContext context,
        CancellationToken cancellationToken)
    {
        var rows = await ReferenceListItemsQuery.LoadAsync(
            context,
            ReferenceListKeys.OpportunityStage,
            cancellationToken);

        return rows.ToDictionary(
            item => item.ItemKey,
            item => new StageRow(item.DisplayLabel, item.Semantics),
            StringComparer.Ordinal);
    }

    internal sealed record StageRow(string Label, ReferenceListItemSemantics Semantics);
}