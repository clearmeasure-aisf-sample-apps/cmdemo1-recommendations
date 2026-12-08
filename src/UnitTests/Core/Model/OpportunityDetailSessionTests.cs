using ClearMeasure.Bootcamp.Core.Model.Opportunities;
using ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class OpportunityDetailSessionTests
{
    [Test]
    public async Task Should_MarkUnavailable_When_FeatureDisabled()
    {
        var state = await OpportunityDetailSession.LoadAsync(false, new StubBusOpportunity(), Guid.NewGuid());

        state.Unavailable.ShouldBeTrue();
        state.Detail.ShouldBeNull();
    }

    [Test]
    public async Task Should_LoadDetail_When_FeatureEnabled()
    {
        var bus = new StubBusOpportunity();
        var state = await OpportunityDetailSession.LoadAsync(true, bus, bus.Detail.Identity.Id);

        state.Detail!.Identity.Name.ShouldBe("Seed Deal");
        state.Detail.Stage.IsClosedWon.ShouldBeTrue();
    }
}

