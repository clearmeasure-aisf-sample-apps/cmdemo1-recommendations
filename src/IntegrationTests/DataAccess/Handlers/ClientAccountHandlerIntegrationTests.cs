using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Handlers;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using ClearMeasure.Bootcamp.IntegrationTests;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace ClearMeasure.Bootcamp.IntegrationTests.DataAccess.Handlers;

[TestFixture]
public class ClientAccountHandlerIntegrationTests
{
    [Test]
    public async Task Should_ListContractClient_FromIntegrationHost()
    {
        var context = TestHost.GetRequiredService<DataContext>();
        var handler = new ClientAccountHandler(context);
        var owner = context.Set<Employee>().First();
        var id = Guid.NewGuid();
        context.Add(new ClientAccount
        {
            Id = id,
            Name = "Integration Client",
            CreatedDate = DateTime.UtcNow,
            AccountStageItemKey = ClientAccountContractStage.ContractClientItemKey,
        });
        await context.SaveChangesAsync();

        var rows = await handler.Handle(new ContractClientAccountsQuery());

        rows.Any(row => row.Id == id).ShouldBeTrue();
        await handler.Handle(new ClientAccountByIdQuery(id));
        (await handler.Handle(new UpdateClientSuccessManagerCommand(id, owner.Id))).Success.ShouldBeTrue();
        (await handler.Handle(new UpdateClientSuccessManagerCommand(id, null))).Success.ShouldBeTrue();
        (await handler.Handle(new UpdateClientSuccessManagerCommand(Guid.NewGuid(), owner.Id))).Success.ShouldBeFalse();
    }

    [Test]
    public async Task Should_RejectInactiveManager_When_UpdatingCsm()
    {
        var context = TestHost.GetRequiredService<DataContext>();
        var handler = new ClientAccountHandler(context);
        var inactive = EmployeeBuilder.Create("inactive-csm").WithActive(false).Build();
        context.Add(inactive);
        var id = Guid.NewGuid();
        context.Add(new ClientAccount
        {
            Id = id,
            Name = "Inactive CSM Client",
            CreatedDate = DateTime.UtcNow,
            AccountStageItemKey = ClientAccountContractStage.ContractClientItemKey,
        });
        await context.SaveChangesAsync();

        var result = await handler.Handle(new UpdateClientSuccessManagerCommand(id, inactive.Id));

        result.Success.ShouldBeFalse();
        result.Message.ShouldContain("active");
    }

    [Test]
    public async Task Should_RejectUnknownManager_When_UpdatingCsm()
    {
        var context = TestHost.GetRequiredService<DataContext>();
        var handler = new ClientAccountHandler(context);
        var id = Guid.NewGuid();
        context.Add(new ClientAccount
        {
            Id = id,
            Name = "Unknown Manager Client",
            CreatedDate = DateTime.UtcNow,
            AccountStageItemKey = ClientAccountContractStage.ContractClientItemKey,
        });
        await context.SaveChangesAsync();

        var result = await handler.Handle(new UpdateClientSuccessManagerCommand(id, Guid.NewGuid()));

        result.Success.ShouldBeFalse();
        result.Message.ShouldContain("not found");
    }
}