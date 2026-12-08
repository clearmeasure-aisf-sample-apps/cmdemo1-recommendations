using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Updates editable fields of an existing library item. Requires
/// <see cref="FeatureFlagNames.RecommendationLibrary"/>.
/// </summary>
[RequiresFeature(FeatureFlagNames.RecommendationLibrary)]
public record UpdateRecommendationCommand(Guid Id, RecommendationLibraryItemContent Content)
    : IRequest<RecommendationResult>, IRemotableRequest;
