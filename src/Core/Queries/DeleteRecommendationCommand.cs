using ClearMeasure.Bootcamp.Core.FeatureFlags;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Deletes a recommendation by id. Requires <see cref="FeatureFlagNames.RecommendationLibrary"/>.
/// </summary>
[RequiresFeature(FeatureFlagNames.RecommendationLibrary)]
public record DeleteRecommendationCommand(Guid Id) : IRequest<RecommendationResult>, IRemotableRequest;
