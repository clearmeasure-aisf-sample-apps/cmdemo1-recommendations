using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model.ClientAccounts;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>Returns one client account for the detail page, or null when missing.</summary>
[RequiresFeature(FeatureFlagNames.Assessments)]
public sealed record ClientAccountByIdQuery(Guid ClientAccountId)
    : IRequest<ClientAccountDetail?>, IRemotableRequest;
