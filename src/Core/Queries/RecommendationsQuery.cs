using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Returns recommendations ordered by pillar then title (each ignoring case). When <see cref="Pillar"/> is
/// given, only that pillar's recommendations are returned, matching ignoring case. Requires
/// <see cref="FeatureFlagNames.RecommendationLibrary"/>.
/// </summary>
[RequiresFeature(FeatureFlagNames.RecommendationLibrary)]
public record RecommendationsQuery(string? Pillar = null) : IRequest<Recommendation[]>, IRemotableRequest;
