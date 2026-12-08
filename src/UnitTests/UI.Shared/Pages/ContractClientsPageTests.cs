using Bunit;
using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;

[TestFixture]
public class ContractClientsPageTests
{
    [Test]
    public async Task Should_RenderClientRow_When_FeatureEnabled()
    {
        var bus = new StubBusContractClients();
        await using var ctx = RecommendationLibraryBunitContext.Create(
            bus,
            EmployeeBuilder.Create("viewer").Build(),
            new StubFeatureFlags().With(FeatureFlagNames.Assessments, true));

        var cut = ctx.Render<CascadingAuthenticationState>(p => p.AddChildContent<ContractClients>());

        await cut.WaitForAssertionAsync(() =>
        {
            cut.Find($"[data-testid={ContractClients.Elements.ClientRow}]").TextContent.ShouldContain("Acme Client");
            cut.Find($"[data-testid={ContractClients.Elements.ClientLink}]").GetAttribute("href")!
                .ShouldContain("recommendations/clients/");
        });
    }

    [Test]
    public async Task Should_ShowUnavailable_When_FeatureDisabled()
    {
        var bus = new StubBusContractClients();
        await using var ctx = RecommendationLibraryBunitContext.Create(
            bus,
            EmployeeBuilder.Create("viewer").Build(),
            new StubFeatureFlags().With(FeatureFlagNames.Assessments, false));

        var cut = ctx.Render<CascadingAuthenticationState>(p => p.AddChildContent<ContractClients>());

        await cut.WaitForAssertionAsync(() =>
            cut.Find($"[data-testid={ContractClients.Elements.Unavailable}]").TextContent.ShouldContain("unavailable"));
    }

    [Test]
    public async Task Should_RenderClientDetailSave_When_FeatureEnabled()
    {
        var bus = new StubBusContractClients();
        await using var ctx = RecommendationLibraryBunitContext.Create(
            bus,
            EmployeeBuilder.Create("viewer").Build(),
            new StubFeatureFlags().With(FeatureFlagNames.Assessments, true));
        var id = bus.ListItems[0].Id;
        var cut = ctx.Render<CascadingAuthenticationState>(p => p.AddChildContent<ContractClientDetail>(parameters =>
            parameters.Add(x => x.ClientAccountId, id)));

        await cut.WaitForAssertionAsync(() =>
            cut.Find($"[data-testid={ContractClientDetail.Elements.SaveCsm}]").ShouldNotBeNull());
        await cut.Find($"[data-testid={ContractClientDetail.Elements.SaveCsm}]").ClickAsync(new MouseEventArgs());
        await cut.WaitForAssertionAsync(() =>
            cut.Find($"[data-testid={ContractClientDetail.Elements.SaveMessage}]").TextContent.ShouldContain("saved"));
    }
}
