using ClearMeasure.Bootcamp.Core.Model.ClientAccounts;
using ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class ClientAccountsSessionsTests
{
    [Test]
    public async Task Should_MarkDetailUnavailable_When_FeatureIsDisabled()
    {
        var bus = new StubBusContractClients();
        var state = await ClientAccountDetailSession.LoadAsync(false, bus, bus.ListItems[0].Id);

        state.Unavailable.ShouldBeTrue();
        state.Body.ShouldBeNull();
    }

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

    [Test]
    public async Task Should_PersistCsm_When_SaveSucceeds()
    {
        var bus = new StubBusContractClients();
        var id = bus.ListItems[0].Id;
        var result = await ClientAccountDetailSession.SaveClientSuccessManagerAsync(bus, id, null);

        result.Success.ShouldBeTrue();
    }

    [Test]
    public async Task Should_OmitRecommendations_When_StageIsNotContractClient()
    {
        var bus = new StubBusContractClients { ContractClientStage = false };
        var state = await ClientAccountDetailSession.LoadAsync(true, bus, bus.ListItems[0].Id);

        state.Body.ShouldNotBeNull();
        state.Body!.Recommendations.ShouldBeNull();
    }

    [Test]
    public async Task Should_LoadRecommendations_When_ContractClientStage()
    {
        var bus = new StubBusContractClients();
        var state = await ClientAccountDetailSession.LoadAsync(true, bus, bus.ListItems[0].Id);

        state.Body.ShouldNotBeNull();
        state.Body!.Recommendations.ShouldNotBeNull();
        state.Body.Recommendations!.Count.ShouldBe(0);
    }
}
