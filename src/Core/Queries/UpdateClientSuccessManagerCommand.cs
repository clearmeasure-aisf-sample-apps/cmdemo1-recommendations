using ClearMeasure.Bootcamp.Core.FeatureFlags;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>Updates the client success manager on a client account.</summary>
[RequiresFeature(FeatureFlagNames.Assessments)]
public sealed record UpdateClientSuccessManagerCommand(Guid ClientAccountId, Guid? ClientSuccessManagerId)
    : IRequest<UpdateClientSuccessManagerResult>, IRemotableRequest;
