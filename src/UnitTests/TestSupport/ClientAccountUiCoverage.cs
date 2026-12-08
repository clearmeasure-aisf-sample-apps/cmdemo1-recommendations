using Bunit;
using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.ClientAccounts;
using ClearMeasure.Bootcamp.UI.Shared.Components;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.TestSupport;

/// <summary>Shared Blazor coverage for contract client UI (unit and integration CRAP gates).</summary>
public static class ClientAccountUiCoverage
{
    public static async Task RunDetailPageSaveAsync()
    {
        var bus = new StubBusContractClients();
        await using var ctx = RecommendationLibraryBunitContext.Create(
            bus,
            EmployeeBuilder.Create("ci-client-ui").Build(),
            new StubFeatureFlags().With(FeatureFlagNames.Assessments, true));
        var id = bus.ListItems[0].Id;
        var cut = ctx.Render<CascadingAuthenticationState>(p => p.AddChildContent<ContractClientDetail>(parameters =>
            parameters.Add(x => x.ClientAccountId, id)));
        await cut.WaitForAssertionAsync(() =>
            cut.Find($"[data-testid={ContractClientDetail.Elements.SaveCsm}]").ShouldNotBeNull());
        await cut.Find($"[data-testid={ContractClientDetail.Elements.SaveCsm}]").ClickAsync(new MouseEventArgs());
    }

    public static void RunDetailViewStates()
    {
        var body = SampleDetailBody();
        using var ctx = new BunitContext();
        ctx.Render<ContractClientDetailView>(p => p.Add(x => x.Unavailable, true));
        ctx.Render<ContractClientDetailView>(p => p.Add(x => x.NotFound, true));
        ctx.Render<ContractClientDetailView>(p => p.Add(x => x.Unavailable, false).Add(x => x.NotFound, false));
        ctx.Render<ContractClientDetailView>(p =>
            p.Add(x => x.Body, body).Add(x => x.ManagerOptions, [EmployeeBuilder.Create("mgr").Build()]));
    }

    public static void RunClientsListViewStates(ContractClientAccountListItem[] items)
    {
        using var ctx = new BunitContext();
        ctx.Render<ContractClientsView>(p => p.Add(x => x.Unavailable, true));
        ctx.Render<ContractClientsView>(p => p.Add(x => x.Unavailable, false).Add(x => x.Items, null));
        ctx.Render<ContractClientsView>(p => p.Add(x => x.Unavailable, false).Add(x => x.Items, items));
    }

    private static ClientAccountDetailBody SampleDetailBody()
    {
        var row = new StubBusContractClients().ListItems[0];
        var detail = new ClientAccountDetail(
            row.Id,
            row.Name,
            new ClientAccountStageInfo(ClientAccountContractStage.ContractClientItemKey, row.AccountStageLabel, true),
            new ClientAccountCsmInfo(null, row.ClientSuccessManagerDisplayName));
        return new ClientAccountDetailBody(detail, [], []);
    }
}
