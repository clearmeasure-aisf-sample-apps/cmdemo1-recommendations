using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Creates an assessment for a client account. Requires <see cref="FeatureFlagNames.Assessments"/>.
/// </summary>
[RequiresFeature(FeatureFlagNames.Assessments)]
public record CreateAssessmentCommand(
    Guid ClientId,
    string Title,
    string? Description,
    AssessmentStatus Status = AssessmentStatus.Draft) : IRequest<CreateAssessmentResult>, IRemotableRequest;
