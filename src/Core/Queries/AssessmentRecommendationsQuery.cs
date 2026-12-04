using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Returns every recommendation attached to an assessment, ordered by creation order (pillar then title).
/// Requires <see cref="FeatureFlagNames.Assessments"/>.
/// </summary>
[RequiresFeature(FeatureFlagNames.Assessments)]
public record AssessmentRecommendationsQuery(Guid AssessmentId)
    : IRequest<AssessmentRecommendation[]>, IRemotableRequest;
