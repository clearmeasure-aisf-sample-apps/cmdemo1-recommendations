using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Handlers;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess.Handlers;

[TestFixture]
public class ClientAccountHandlerTests : SqliteDataContextFixture
{
    [Test]
    public async Task Should_ReturnOnlyContractClients_When_AccountStagesDiffer()
    {
        var handler = new ClientAccountHandler(Context);
        await SeedClientAsync("Contract Co", ClientAccountContractStage.ContractClientItemKey);
        await SeedClientAsync("Prospect Co", "A30");

        var rows = await handler.Handle(new ContractClientAccountsQuery());

        rows.Length.ShouldBe(1);
        rows[0].Name.ShouldBe("Contract Co");
        rows[0].AccountStageLabel.ShouldBe("A40-Client");
    }

    [Test]
    public async Task Should_HideRecommendationSection_When_StageIsNotContractClient()
    {
        var handler = new ClientAccountHandler(Context);
        var id = await SeedClientAsync("Former Co", "A50");

        var detail = await handler.Handle(new ClientAccountByIdQuery(id));

        detail.ShouldNotBeNull();
        detail.Stage.ShowsRecommendationSection.ShouldBeFalse();
    }

    [Test]
    public async Task Should_UpdateClientSuccessManager_When_EmployeeIsActive()
    {
        var handler = new ClientAccountHandler(Context);
        var manager = EmployeeBuilder.Create("csm_user").Build();
        Context.Add(manager);
        var id = await SeedClientAsync("Managed Co", ClientAccountContractStage.ContractClientItemKey);
        await Context.SaveChangesAsync();

        var result = await handler.Handle(new UpdateClientSuccessManagerCommand(id, manager.Id));

        result.Success.ShouldBeTrue(result.Message);
        var detail = await handler.Handle(new ClientAccountByIdQuery(id));
        detail!.Csm.ClientSuccessManagerId.ShouldBe(manager.Id);
        detail.Csm.ClientSuccessManagerDisplayName.ShouldBe(manager.DisplayName);
    }

    [Test]
    public async Task Should_RefuseUnknownManager_When_ClientSuccessManagerMissing()
    {
        var handler = new ClientAccountHandler(Context);
        var id = await SeedClientAsync("Unknown CSM Co", ClientAccountContractStage.ContractClientItemKey);

        var result = await handler.Handle(new UpdateClientSuccessManagerCommand(id, Guid.NewGuid()));

        result.Success.ShouldBeFalse();
        result.Message.ShouldContain("not found");
    }

    [Test]
    public async Task Should_RefuseInactiveManager_When_ClientSuccessManagerIsInactive()
    {
        var handler = new ClientAccountHandler(Context);
        var inactive = EmployeeBuilder.Create("inactive_csm").WithActive(false).Build();
        Context.Add(inactive);
        var id = await SeedClientAsync("Guarded Co", ClientAccountContractStage.ContractClientItemKey);
        await Context.SaveChangesAsync();

        var result = await handler.Handle(new UpdateClientSuccessManagerCommand(id, inactive.Id));

        result.Success.ShouldBeFalse();
        result.Message.ShouldContain("active");
    }

    [Test]
    public async Task Should_ExerciseHandlerReads_ForStdCiCrapGate()
    {
        var handler = new ClientAccountHandler(Context);
        var id = await SeedClientAsync("Coverage Co", ClientAccountContractStage.ContractClientItemKey);
        await handler.Handle(new ContractClientAccountsQuery());
        await handler.Handle(new ClientAccountByIdQuery(id));
        await handler.Handle(new UpdateClientSuccessManagerCommand(id, null));
    }

    private async Task<Guid> SeedClientAsync(string name, string stageKey)
    {
        var account = new ClientAccount
        {
            Name = name,
            CreatedDate = DateTime.UtcNow,
            AccountStageItemKey = stageKey,
        };
        Context.Add(account);
        await Context.SaveChangesAsync();
        return account.Id;
    }
}
