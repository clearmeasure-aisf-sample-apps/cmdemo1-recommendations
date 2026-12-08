using Bunit;
using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.UI.Shared.Components;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;
using Microsoft.AspNetCore.Components.Authorization;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.TestSupport;

/// <summary>Shared Blazor coverage for opportunity panel UI (unit and integration CRAP gates).</summary>
public static class OpportunityUiCoverage
{
    public static void RunPanelViewStates()
    {
        var detail = new StubBusOpportunity().Detail;
        using var ctx = new BunitContext();
        ctx.Render<OpportunityPanelView>(p => p.Add(x => x.Unavailable, true));
        ctx.Render<OpportunityPanelView>(p => p.Add(x => x.NotFound, true));
        ctx.Render<OpportunityPanelView>(p => p.Add(x => x.Unavailable, false).Add(x => x.NotFound, false));
        ctx.Render<OpportunityPanelView>(p =>
            p.Add(x => x.Unavailable, false).Add(x => x.NotFound, false).Add(x => x.Detail, detail));
    }

    public static async Task RunDetailPageAsync()
    {
        var bus = new StubBusOpportunity();
        await using var ctx = RecommendationLibraryBunitContext.Create(
            bus,
            EmployeeBuilder.Create("ci-opp-ui").Build(),
            new StubFeatureFlags().With(FeatureFlagNames.Assessments, true));
        var cut = ctx.Render<CascadingAuthenticationState>(p => p.AddChildContent<OpportunityDetailPage>(parameters =>
            parameters.Add(x => x.OpportunityId, bus.Detail.Identity.Id)));
        await cut.WaitForAssertionAsync(() =>
            cut.Find($"[data-testid={OpportunityDetailPage.Elements.StageLabel}]").ShouldNotBeNull());
    }
}

