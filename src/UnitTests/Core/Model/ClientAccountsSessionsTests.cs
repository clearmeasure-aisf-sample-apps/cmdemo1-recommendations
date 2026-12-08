using ClearMeasure.Bootcamp.Core.Model.ClientAccounts;
using ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class ClientAccountsSessionsTests
{
    [Test]
    public async Task Should_MarkListUnavailable_When_FeatureIsDisabled()
    {
        var state = await ClientAccountsListSession.LoadAsync(false, new StubBusContractClients());

        state.Unavailable.ShouldBeTrue();
        state.Items.ShouldBeNull();
    }

    [Test]
    public async Task Should_LoadListRows_When_FeatureIsEnabled()
    {
        var bus = new StubBusContractClients();
        var state = await ClientAccountsListSession.LoadAsync(true, bus);

        state.Unavailable.ShouldBeFalse();
        state.Items!.Length.ShouldBe(1);
        state.Items[0].Name.ShouldBe("Acme Client");
    }

    [Test]
    public async Task Should_MarkDetailNotFound_When_Missing()
    {
        var bus = new StubBusContractClients { ListItems = [] };
        var state = await ClientAccountDetailSession.LoadAsync(true, bus, Guid.NewGuid());

        state.NotFound.ShouldBeTrue();
        state.Body.ShouldBeNull();
    }
}