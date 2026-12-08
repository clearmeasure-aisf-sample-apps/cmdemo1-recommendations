using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Handlers;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using ClearMeasure.Bootcamp.IntegrationTests;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace ClearMeasure.Bootcamp.IntegrationTests.DataAccess.Handlers;

[TestFixture]
public class OpportunityHandlerIntegrationTests
{
    [Test]
    public async Task Should_ReadOpportunity_FromIntegrationHost()
    {
        var context = TestHost.GetRequiredService<DataContext>();
        var handler = new OpportunityHandler(context);
        var owner = context.Set<Employee>().First();
        var account = new ClientAccount { Name = "Int Client", CreatedDate = DateTime.UtcNow };
        context.Add(account);
        var dealId = Guid.NewGuid();
        context.Add(new Opportunity
        {
            Id = dealId,
            Name = "Integration Deal",
            ClientAccountId = account.Id,
            StageItemKey = "ClosedWon",
            ClosingDate = new DateOnly(2026, 5, 1),
            OwnerId = owner.Id,
            CreatedDate = DateTime.UtcNow,
        });
        await context.SaveChangesAsync();

        var detail = await handler.Handle(new OpportunityByIdQuery(dealId));

        detail.ShouldNotBeNull();
        detail!.Stage.IsClosedWon.ShouldBeTrue();
    }
}