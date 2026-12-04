using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Returns every assessment for a client, ordered by creation date descending.
/// Requires <see cref="FeatureFlagNames.Assessments"/>.
/// </summary>
[RequiresFeature(FeatureFlagNames.Assessments)]
public record AssessmentsByClientQuery(Guid ClientId) : IRequest<Assessment[]>, IRemotableRequest;
