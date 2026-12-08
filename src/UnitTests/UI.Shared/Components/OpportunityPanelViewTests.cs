using ClearMeasure.Bootcamp.UnitTests.TestSupport;

namespace ClearMeasure.Bootcamp.UnitTests.UI.Shared.Components;

[TestFixture]
public class OpportunityPanelViewTests
{
    [Test]
    public void Should_Render_AllPanelStates_ForStdCiCrapGate()
    {
        OpportunityUiCoverage.RunPanelViewStates();
    }
}