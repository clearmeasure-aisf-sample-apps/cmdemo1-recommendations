using ClearMeasure.Bootcamp.Core.FeatureFlags;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Adds a library recommendation to an assessment, creating an assessment recommendation derived from it.
/// Requires <see cref="FeatureFlagNames.Assessments"/>.
/// </summary>
[RequiresFeature(FeatureFlagNames.Assessments)]
public record AddLibraryRecommendationToAssessmentCommand(Guid AssessmentId, Guid LibraryRecommendationId)
    : IRequest<AddLibraryRecommendationToAssessmentResult>, IRemotableRequest;
