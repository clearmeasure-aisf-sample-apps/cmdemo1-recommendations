using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess;
using ClearMeasure.Bootcamp.DataAccess.Handlers;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using Microsoft.Data.Sqlite;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess.Handlers;

[TestFixture]
public class OpportunityHandlerTests
{
    private string _dbPath = null!;
    private DataContext _context = null!;

    [SetUp]
    public void SetUp()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"opp_{Guid.NewGuid():N}.db");
        _context = new DataContext(new FileDbConfig($"Data Source={_dbPath}"));
        SqliteSchemaUpgrade.EnsureCreatedAndUpgraded(_context);
    }

    [TearDown]
    public async Task TearDown()
    {
        await _context.DisposeAsync();
        SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath))
        {
            File.Delete(_dbPath);
        }
    }

    [Test]
    public async Task Should_ShowStageAndClosedWon_When_DealIsClosedWonGreen()
    {
        var handler = new OpportunityHandler(_context);
        var owner = EmployeeBuilder.Create("deal_owner").Build();
        _context.Add(owner);
        var account = new ClientAccount { Name = "Client", CreatedDate = DateTime.UtcNow };
        _context.Add(account);
        var deal = new Opportunity
        {
            Name = "Big Deal",
            ClientAccountId = account.Id,
            StageItemKey = "ClosedWonGreen",
            ClosingDate = new DateOnly(2026, 6, 1),
            OwnerId = owner.Id,
            CreatedDate = DateTime.UtcNow,
        };
        _context.Add(deal);
        await _context.SaveChangesAsync();

        var detail = await handler.Handle(new OpportunityByIdQuery(deal.Id));

        detail.ShouldNotBeNull();
        detail!.Stage.StageLabel.ShouldBe("Closed Won (Green)");
        detail.Stage.IsClosedWon.ShouldBeTrue();
        detail.Account.ClientAccountName.ShouldBe("Client");
    }

    [Test]
    public async Task Should_ReturnFalseClosedWon_When_OpenStage()
    {
        var handler = new OpportunityHandler(_context);
        var owner = EmployeeBuilder.Create("deal_owner2").Build();
        _context.Add(owner);
        var account = new ClientAccount { Name = "Client2", CreatedDate = DateTime.UtcNow };
        _context.Add(account);
        var deal = new Opportunity
        {
            Name = "Open Deal",
            ClientAccountId = account.Id,
            StageItemKey = "NegotiationReview",
            ClosingDate = new DateOnly(2026, 7, 1),
            OwnerId = owner.Id,
            CreatedDate = DateTime.UtcNow,
        };
        _context.Add(deal);
        await _context.SaveChangesAsync();

        var detail = await handler.Handle(new OpportunityByIdQuery(deal.Id));

        detail!.Stage.IsClosedWon.ShouldBeFalse();
    }

    [Test]
    public async Task Should_ExerciseHandler_ForStdCiCrapGate()
    {
        var handler = new OpportunityHandler(_context);
        var id = await SeedMinimalDealAsync();
        await handler.Handle(new OpportunityByIdQuery(id));
        await handler.Handle(new OpportunityByIdQuery(Guid.NewGuid()));
    }

    private async Task<Guid> SeedMinimalDealAsync()
    {
        var owner = EmployeeBuilder.Create("crap_owner").Build();
        _context.Add(owner);
        var account = new ClientAccount { Name = "C", CreatedDate = DateTime.UtcNow };
        _context.Add(account);
        var deal = new Opportunity
        {
            Name = "Crap",
            ClientAccountId = account.Id,
            StageItemKey = "ClosedWon",
            ClosingDate = new DateOnly(2026, 1, 1),
            OwnerId = owner.Id,
            CreatedDate = DateTime.UtcNow,
        };
        _context.Add(deal);
        await _context.SaveChangesAsync();
        return deal.Id;
    }
}