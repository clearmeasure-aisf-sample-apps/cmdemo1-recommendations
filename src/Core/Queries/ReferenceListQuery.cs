using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Returns reference list rows, optionally filtered to one list. Rows are ordered by
/// <see cref="ReferenceListItem.SortOrder"/> then <see cref="ReferenceListItem.ItemKey"/>.
/// </summary>
/// <param name="ListKey">When set, only this list (for example <see cref="ReferenceListKeys.Pillar"/>).</param>
[RequiresFeature(FeatureFlagNames.Recommendations)]
public record ReferenceListQuery(string? ListKey = null) : IRequest<ReferenceListItem[]>, IRemotableRequest;
