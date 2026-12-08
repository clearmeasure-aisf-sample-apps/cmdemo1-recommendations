using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Renames the display label for a reference list row. Only Administrators may change pillar labels (spec feature 2).
/// Stored <see cref="ReferenceListItem.ItemKey"/> values are never modified.
/// </summary>
[RequiresFeature(FeatureFlagNames.Recommendations)]
public record UpdateReferenceListItemLabelCommand(
    string ListKey,
    string ItemKey,
    string DisplayLabel) : IRequest<UpdateReferenceListItemLabelResult>, IRemotableRequest
{
    /// <summary>Only pillar display names are user-renamable in feature 2.</summary>
    public bool TargetsRenamableList() =>
        string.Equals(ListKey, ReferenceListKeys.Pillar, StringComparison.Ordinal);
}
