using ClearMeasure.Bootcamp.Core.FeatureFlags;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Creates a reusable recommendation in the given pillar. Requires
/// <see cref="FeatureFlagNames.RecommendationLibrary"/>.
/// </summary>
[RequiresFeature(FeatureFlagNames.RecommendationLibrary)]
public record CreateRecommendationCommand(string Pillar, string Title, string? Body)
    : IRequest<RecommendationResult>, IRemotableRequest
{
    /// <summary>
    /// Stored-data rules for in-process create: duplicate (pillar, title) ignoring case. Shape rules run in
    /// the handler. An empty list means the recommendation can be created; handlers map violations to a
    /// failed <see cref="RecommendationResult"/> — never an exception.
    /// </summary>
    public IReadOnlyList<string> FindRuleViolations(IEnumerable<(string Pillar, string Title)> existing)
    {
        var pillar = Pillar.Trim();
        var title = Title.Trim();
        return existing.Any(e => e.Pillar.Equals(pillar, StringComparison.OrdinalIgnoreCase) &&
                                 e.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
            ? [$"A recommendation titled '{title}' already exists in the {pillar} pillar."]
            : [];
    }
}
