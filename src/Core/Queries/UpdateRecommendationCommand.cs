using ClearMeasure.Bootcamp.Core.FeatureFlags;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Updates the pillar, title and body of an existing recommendation. Requires
/// <see cref="FeatureFlagNames.RecommendationLibrary"/>.
/// </summary>
[RequiresFeature(FeatureFlagNames.RecommendationLibrary)]
public record UpdateRecommendationCommand(Guid Id, string Pillar, string Title, string? Body)
    : IRequest<RecommendationResult>, IRemotableRequest
{
    /// <summary>
    /// Stored-data rules for in-process update: duplicate (pillar, title) ignoring case among the other
    /// recommendations (the row being updated is excluded by the caller). An empty list means the update can
    /// be applied; handlers map violations to a failed <see cref="RecommendationResult"/>.
    /// </summary>
    public IReadOnlyList<string> FindRuleViolations(IEnumerable<(string Pillar, string Title)> others)
    {
        var pillar = Pillar.Trim();
        var title = Title.Trim();
        return others.Any(e => e.Pillar.Equals(pillar, StringComparison.OrdinalIgnoreCase) &&
                               e.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
            ? [$"A recommendation titled '{title}' already exists in the {pillar} pillar."]
            : [];
    }
}
