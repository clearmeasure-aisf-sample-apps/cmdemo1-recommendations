using Bunit;
using ClearMeasure.Bootcamp.UI.Shared.Components;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.UI.Shared.Components;

[TestFixture]
public class OpportunityPanelViewTests
{
    [Test]
    public void Should_RenderAllStatusBranches_When_ParametersChange()
    {
        var detail = new StubBusOpportunity().Detail;
        using var ctx = new BunitContext();
        ctx.Render<OpportunityPanelView>(p => p.Add(x => x.Unavailable, true));
        ctx.Render<OpportunityPanelView>(p => p.Add(x => x.NotFound, true));
        ctx.Render<OpportunityPanelView>(p => p.Add(x => x.Unavailable, false).Add(x => x.NotFound, false));
        var cut = ctx.Render<OpportunityPanelView>(p =>
            p.Add(x => x.Unavailable, false).Add(x => x.NotFound, false).Add(x => x.Detail, detail));
        cut.Find($"[data-testid={OpportunityDetailPage.Elements.StageLabel}]").TextContent.ShouldBe("Closed Won");
    }
}
