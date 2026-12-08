using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Handlers;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using ClearMeasure.Bootcamp.IntegrationTests;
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
    }
}