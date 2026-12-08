using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>Loads account stage labels and contract-client keys from reference data.</summary>
internal static class ClientAccountStageLookup
{
    internal static async Task<StageLookup> LoadAsync(DataContext context, CancellationToken cancellationToken)
    {
        var rows = await context.Set<ReferenceListItem>()
            .AsNoTracking()
            .Where(item => item.ListKey == ReferenceListKeys.AccountStage)
            .ToListAsync(cancellationToken);

        var contractKeys = rows
            .Where(item => ClientAccountContractStage.IsContractClient(item.ItemKey, item.Semantics))
            .Select(item => item.ItemKey)
            .ToHashSet(StringComparer.Ordinal);

        var labels = rows.ToDictionary(item => item.ItemKey, item => item.DisplayLabel, StringComparer.Ordinal);
        return new StageLookup(contractKeys, labels);
    }

    internal sealed record StageLookup(HashSet<string> ContractClientStageKeys, Dictionary<string, string> LabelsByItemKey)
    {
        internal string LabelFor(string itemKey) =>
            LabelsByItemKey.TryGetValue(itemKey, out var label) ? label : itemKey;

        internal bool IsContractClient(string itemKey) => ContractClientStageKeys.Contains(itemKey);
    }
}
