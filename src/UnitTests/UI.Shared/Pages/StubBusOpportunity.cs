using ClearMeasure.Bootcamp.Core.Model.Opportunities;
using ClearMeasure.Bootcamp.Core.Queries;
using MediatR;

namespace ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;

/// <summary>Stub bus for opportunity panel tests.</summary>
public sealed class StubBusOpportunity : StubBus
{
    public OpportunityDetail Detail { get; init; } = new(
        new OpportunityIdentity(Guid.Parse("22222222-2222-2222-2222-222222222222"), "Seed Deal"),
        new OpportunityStageInfo("ClosedWon", "Closed Won", true),
        new OpportunityAccountLink(Guid.Parse("33333333-3333-3333-3333-333333333333"), "Acme Client"),
        new OpportunityDealFacts(
            new DateOnly(2026, 3, 15),
            12000m,
            new OpportunityOwnershipInfo("Pat Owner", null),
            "Notes"));

    public override Task<TResponse> Send<TResponse>(IRequest<TResponse> request) =>
        request switch
        {
            OpportunityByIdQuery query when query.OpportunityId == Detail.Identity.Id =>
                Task.FromResult<TResponse>((TResponse)(object)Detail),
            OpportunityByIdQuery => Task.FromResult<TResponse>(default!),
            _ => base.Send(request),
        };
}