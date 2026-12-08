using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model.Opportunities;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>Returns one opportunity for the deal panel, or null when missing.</summary>
[RequiresFeature(FeatureFlagNames.Assessments)]
public sealed record OpportunityByIdQuery(Guid OpportunityId)
    : IRequest<OpportunityDetail?>, IRemotableRequest;
