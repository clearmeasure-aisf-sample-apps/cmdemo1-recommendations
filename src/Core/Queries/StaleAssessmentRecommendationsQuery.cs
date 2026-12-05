using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Returns assessment recommendations that have not progressed within the stale threshold, oldest first.
/// </summary>
[RequiresFeature(FeatureFlagNames.Assessments)]
public sealed record StaleAssessmentRecommendationsQuery : IRequest<AssessmentRecommendation[]>, IRemotableRequest;
