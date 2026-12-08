using ClearMeasure.Bootcamp.Core.FeatureFlags;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Updates the pillar, title and body of an existing recommendation. Requires
/// <see cref="FeatureFlagNames.RecommendationLibrary"/>.
/// </summary>
[RequiresFeature(FeatureFlagNames.RecommendationLibrary)]
public record UpdateRecommendationCommand(
    Guid Id,
    string Title,
    string? Body,
    string? DefaultPriority,
    bool Active)
    : IRequest<RecommendationResult>, IRemotableRequest;
