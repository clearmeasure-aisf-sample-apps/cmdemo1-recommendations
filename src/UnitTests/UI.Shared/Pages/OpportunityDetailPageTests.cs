using Bunit;
using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using Microsoft.AspNetCore.Components.Authorization;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;

[TestFixture]
public class OpportunityDetailPageTests
{
    [Test]
    public async Task Should_RenderStage_When_FeatureEnabled()
    {
        var bus = new StubBusOpportunity();
        await using var ctx = RecommendationLibraryBunitContext.Create(
            bus,
            EmployeeBuilder.Create("viewer").Build(),
            new StubFeatureFlags().With(FeatureFlagNames.Assessments, true));

        var cut = ctx.Render<CascadingAuthenticationState>(p => p.AddChildContent<OpportunityDetailPage>(parameters => parameters.Add(x => x.OpportunityId, bus.Detail.Identity.Id)));

        await cut.WaitForAssertionAsync(() =>
        {
            cut.Find($"[data-testid={OpportunityDetailPage.Elements.StageLabel}]").TextContent.ShouldBe("Closed Won");
            cut.Find($"[data-testid={OpportunityDetailPage.Elements.AccountLink}]").TextContent.ShouldContain("Acme");
        });
    }
}

