using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Returns a single assessment by its id, or null when not found.
/// Requires <see cref="FeatureFlagNames.Assessments"/>.
/// </summary>
[RequiresFeature(FeatureFlagNames.Assessments)]
public record AssessmentByIdQuery(Guid Id) : IRequest<Assessment?>, IRemotableRequest;
