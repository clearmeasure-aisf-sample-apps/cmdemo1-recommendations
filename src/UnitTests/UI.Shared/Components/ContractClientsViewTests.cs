using Bunit;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.ClientAccounts;
using ClearMeasure.Bootcamp.UI.Shared.Components;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.UI.Shared.Components;

[TestFixture]
public class ContractClientsViewTests
{
    [Test]
    public void Should_RenderTableRows_When_ItemsProvided()
    {
        using var ctx = new BunitContext();
        var items = new[]
        {
            new ContractClientAccountListItem(Guid.NewGuid(), "Beta Corp", "A40-Client", "Sam CSM"),
        };

        var cut = ctx.Render<ContractClientsView>(parameters => parameters
            .Add(p => p.Unavailable, false)
            .Add(p => p.Items, items));

        cut.Find($"[data-testid={ContractClients.Elements.ClientRow}]").TextContent.ShouldContain("Beta Corp");
    }

    [Test]
    public void Should_RenderUnavailable_When_FeatureOff()
    {
        using var ctx = new BunitContext();
        var cut = ctx.Render<ContractClientsView>(parameters => parameters.Add(p => p.Unavailable, true));
        cut.Markup.ShouldContain("unavailable");
    }

    [Test]
    public void Should_RenderLoading_When_ItemsMissing()
    {
        using var ctx = new BunitContext();
        var cut = ctx.Render<ContractClientsView>(parameters => parameters
            .Add(p => p.Unavailable, false)
            .Add(p => p.Items, null));
        cut.Markup.ShouldContain("Loading");
    }

    [Test]
    public void Should_RenderDetailView_When_BodyPresent()
    {
        var row = new StubBusContractClients().ListItems[0];
        var detail = new ClientAccountDetail(
            row.Id,
            row.Name,
            new ClientAccountStageInfo(ClientAccountContractStage.ContractClientItemKey, row.AccountStageLabel, true),
            new ClientAccountCsmInfo(null, row.ClientSuccessManagerDisplayName));
        var body = new ClientAccountDetailBody(detail, [], []);
        using var ctx = new BunitContext();
        ctx.Render<ContractClientDetailView>(p => p.Add(x => x.Unavailable, true));
        ctx.Render<ContractClientDetailView>(p => p.Add(x => x.NotFound, true));
        ctx.Render<ContractClientDetailView>(p => p.Add(x => x.Unavailable, false).Add(x => x.NotFound, false));
        ctx.Render<ContractClientDetailView>(p =>
            p.Add(x => x.Body, body).Add(x => x.ManagerOptions, [EmployeeBuilder.Create("mgr").Build()]));
    }
}
