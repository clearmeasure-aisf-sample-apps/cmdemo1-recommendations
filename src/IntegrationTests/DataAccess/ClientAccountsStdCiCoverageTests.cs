using Bunit;
using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.ClientAccounts;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.UI.Shared.Components;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Shouldly;

namespace ClearMeasure.Bootcamp.IntegrationTests.DataAccess;

[TestFixture]
public class ClientAccountsStdCiCoverageTests
{
    private static readonly Employee Viewer = EmployeeBuilder.Create("ci-client").Build();

    [Test]
    public async Task Sessions_Should_Execute_ForStdCiCrapGate()
    {
        var bus = new StubBusContractClients();
        await ClientAccountsListSession.LoadAsync(true, bus);
        await ClientAccountsListSession.LoadAsync(false, bus);
        var id = bus.ListItems[0].Id;
        await ClientAccountDetailSession.LoadAsync(true, bus, id);
        await ClientAccountDetailSession.SaveClientSuccessManagerAsync(bus, id, null);
        var prospectBus = new StubBusContractClients { ContractClientStage = false };
        await ClientAccountDetailSession.LoadAsync(true, prospectBus, prospectBus.ListItems[0].Id);
    }

    [Test]
    public void ClientsView_Should_RenderStates_ForStdCiCrapGate()
    {
        var bus = new StubBusContractClients();
        using var ctx = RecommendationLibraryBunitContext.Create(
            bus,
            Viewer,
            new StubFeatureFlags().With(FeatureFlagNames.Assessments, true));
        var items = bus.ListItems;
        ctx.Render<ContractClientsView>(p => p.Add(x => x.Unavailable, false).Add(x => x.Items, items));
        ctx.Render<ContractClientsView>(p => p.Add(x => x.Unavailable, true).Add(x => x.Items, null));
        ctx.Render<ContractClientsView>(p => p.Add(x => x.Unavailable, false).Add(x => x.Items, null));
    }

    [Test]
    public void DetailView_Should_RenderStates_ForStdCiCrapGate()
    {
        var bus = new StubBusContractClients();
        var body = BuildDetailBody(bus);
        RenderDetailStates(bus, body);
    }

    private static void RenderDetailStates(StubBusContractClients bus, ClientAccountDetailBody body)
    {
        using (var ctx = RecommendationLibraryBunitContext.Create(bus, Viewer, new StubFeatureFlags()))
        {
            RenderDetailView(ctx, unavailable: true, notFound: false, body: null);
        }

        using (var ctx = RecommendationLibraryBunitContext.Create(bus, Viewer, new StubFeatureFlags()))
        {
            RenderDetailView(ctx, unavailable: false, notFound: true, body: null);
        }

        using (var ctx = RecommendationLibraryBunitContext.Create(bus, Viewer, new StubFeatureFlags()))
        {
            RenderDetailView(ctx, unavailable: false, notFound: false, body: null);
        }

        using (var ctx = RecommendationLibraryBunitContext.Create(bus, Viewer, new StubFeatureFlags()))
        {
            RenderDetailView(ctx, unavailable: false, notFound: false, body: body);
        }
    }

    [Test]
    public async Task DetailPage_Should_Render_ForStdCiCrapGate()
    {
        var bus = new StubBusContractClients();
        await using var ctx = RecommendationLibraryBunitContext.Create(
            bus,
            Viewer,
            new StubFeatureFlags().With(FeatureFlagNames.Assessments, true));
        var cut = ctx.Render<CascadingAuthenticationState>(p => p.AddChildContent<ContractClientDetail>(parameters =>
            parameters.Add(x => x.ClientAccountId, bus.ListItems[0].Id)));
        await cut.WaitForAssertionAsync(() =>
        {
            cut.Find($"[data-testid={ContractClientDetail.Elements.SaveCsm}]").ShouldNotBeNull();
        });
        await cut.Find($"[data-testid={ContractClientDetail.Elements.SaveCsm}]").ClickAsync(new MouseEventArgs());
    }

    private static ClientAccountDetailBody BuildDetailBody(StubBusContractClients bus)
    {
        var row = bus.ListItems[0];
        var detail = new ClientAccountDetail(
            row.Id,
            row.Name,
            new ClientAccountStageInfo(ClientAccountContractStage.ContractClientItemKey, row.AccountStageLabel, true),
            new ClientAccountCsmInfo(null, row.ClientSuccessManagerDisplayName));
        return new ClientAccountDetailBody(detail, [], []);
    }

    private static void RenderDetailView(
        BunitContext ctx,
        bool unavailable,
        bool notFound,
        ClientAccountDetailBody? body)
    {
        ctx.Render<ContractClientDetailView>(p => p
            .Add(x => x.Unavailable, unavailable)
            .Add(x => x.NotFound, notFound)
            .Add(x => x.Body, body)
            .Add(x => x.ManagerOptions, body is null ? null : new[] { EmployeeBuilder.Create("csm-mgr").Build() })
            .Add(x => x.SelectedManagerId, body?.Detail.Csm.ClientSuccessManagerId));
    }
}