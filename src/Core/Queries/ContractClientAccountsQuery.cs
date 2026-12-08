using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model.ClientAccounts;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>Returns A40-Client accounts for the clients list (spec feature 4).</summary>
[RequiresFeature(FeatureFlagNames.Assessments)]
public sealed record ContractClientAccountsQuery : IRequest<ContractClientAccountListItem[]>, IRemotableRequest;
