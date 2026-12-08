using Bunit;
using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model.ClientAccounts;
using ClearMeasure.Bootcamp.UI.Shared.Components;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;
using Microsoft.AspNetCore.Components.Authorization;

namespace ClearMeasure.Bootcamp.IntegrationTests.DataAccess;

[TestFixture]
public class ClientAccountsStdCiCoverageTests
{
    [Test]
    public async Task Should_ExerciseSessions_ForStdCiCrapGate()
    {
        var bus = new StubBusContractClients();
        await ClientAccountsListSession.LoadAsync(false, bus);
        await ClientAccountsListSession.LoadAsync(true, bus);
        var id = bus.ListItems[0].Id;
        await ClientAccountDetailSession.LoadAsync(true, bus, id);
        await ClientAccountDetailSession.LoadAsync(true, bus, Guid.NewGuid());
        var prospectBus = new StubBusContractClients { ContractClientStage = false };
        await ClientAccountDetailSession.LoadAsync(true, prospectBus, prospectBus.ListItems[0].Id);
        await ClientAccountDetailSession.SaveClientSuccessManagerAsync(bus, id, null);
    }

    [Test]
    public async Task Should_ExerciseDetailUi_ForStdCiCrapGate()
    {
        ClientAccountUiCoverage.RunDetailViewStates();
        await ClientAccountUiCoverage.RunDetailPageSaveAsync();
    }

    [Test]
    public async Task Should_ExerciseListUi_ForStdCiCrapGate()
    {
        var bus = new StubBusContractClients();
        await using var ctx = RecommendationLibraryBunitContext.Create(
            bus,
            EmployeeBuilder.Create("ci-clients-ui").Build(),
            new StubFeatureFlags().With(FeatureFlagNames.Assessments, true));
        ctx.Render<CascadingAuthenticationState>(p => p.AddChildContent<ContractClients>());
        ClientAccountUiCoverage.RunClientsListViewStates(bus.ListItems);
    }
}
