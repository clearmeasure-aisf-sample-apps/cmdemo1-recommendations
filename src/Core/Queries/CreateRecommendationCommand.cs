using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Creates a reusable recommendation in the given pillar. Requires
/// <see cref="FeatureFlagNames.RecommendationLibrary"/>.
/// </summary>
[RequiresFeature(FeatureFlagNames.RecommendationLibrary)]
public record CreateRecommendationCommand(
    string LibraryId,
    string Pillar,
    RecommendationLibraryItemContent Content)
    : IRequest<RecommendationResult>, IRemotableRequest
{
    /// <summary>
    /// Stored-data rules for in-process create: duplicate <see cref="LibraryId"/> ignoring case.
    /// </summary>
    public IReadOnlyList<string> FindRuleViolations(IEnumerable<string> existingLibraryIds)
    {
        var libraryId = LibraryId.Trim();
        return existingLibraryIds.Any(id => id.Equals(libraryId, StringComparison.OrdinalIgnoreCase))
            ? [$"Library ID '{libraryId}' is already in use."]
            : [];
    }
}
