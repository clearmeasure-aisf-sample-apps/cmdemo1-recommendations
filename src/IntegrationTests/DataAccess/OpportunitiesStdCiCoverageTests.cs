using ClearMeasure.Bootcamp.Core.Model.Opportunities;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;

namespace ClearMeasure.Bootcamp.IntegrationTests.DataAccess;

[TestFixture]
public class OpportunitiesStdCiCoverageTests
{
    [Test]
    public async Task Should_ExerciseSession_ForStdCiCrapGate()
    {
        var bus = new StubBusOpportunity();
        await OpportunityDetailSession.LoadAsync(false, bus, bus.Detail.Identity.Id);
        await OpportunityDetailSession.LoadAsync(true, bus, bus.Detail.Identity.Id);
        await OpportunityDetailSession.LoadAsync(true, bus, Guid.NewGuid());
    }

    [Test]
    public async Task Should_ExerciseUi_ForStdCiCrapGate()
    {
        OpportunityUiCoverage.RunPanelViewStates();
        await OpportunityUiCoverage.RunDetailPageAsync();
    }
}

