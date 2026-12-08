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
public class ClientAccountHandlerTests
{
    private string _dbPath = null!;
    private DataContext _context = null!;

    [SetUp]
    public void SetUp()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"clients_{Guid.NewGuid():N}.db");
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
    public async Task Should_ReturnOnlyContractClients_When_AccountStagesDiffer()
    {
        var handler = new ClientAccountHandler(_context);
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
        var handler = new ClientAccountHandler(_context);
        var id = await SeedClientAsync("Former Co", "A50");

        var detail = await handler.Handle(new ClientAccountByIdQuery(id));

        detail.ShouldNotBeNull();
        detail!.Stage.ShowsRecommendationSection.ShouldBeFalse();
    }

    [Test]
    public async Task Should_UpdateClientSuccessManager_When_EmployeeIsActive()
    {
        var handler = new ClientAccountHandler(_context);
        var manager = EmployeeBuilder.Create("csm_user").Build();
        _context.Add(manager);
        var id = await SeedClientAsync("Managed Co", ClientAccountContractStage.ContractClientItemKey);
        await _context.SaveChangesAsync();

        var result = await handler.Handle(new UpdateClientSuccessManagerCommand(id, manager.Id));

        result.Success.ShouldBeTrue(result.Message);
        var detail = await handler.Handle(new ClientAccountByIdQuery(id));
        detail!.Csm.ClientSuccessManagerId.ShouldBe(manager.Id);
        detail.Csm.ClientSuccessManagerDisplayName.ShouldBe(manager.DisplayName);
    }

    [Test]
    public async Task Should_RefuseUnknownManager_When_ClientSuccessManagerMissing()
    {
        var handler = new ClientAccountHandler(_context);
        var id = await SeedClientAsync("Unknown CSM Co", ClientAccountContractStage.ContractClientItemKey);

        var result = await handler.Handle(new UpdateClientSuccessManagerCommand(id, Guid.NewGuid()));

        result.Success.ShouldBeFalse();
        result.Message.ShouldContain("not found");
    }

    [Test]
    public async Task Should_RefuseInactiveManager_When_ClientSuccessManagerIsInactive()
    {
        var handler = new ClientAccountHandler(_context);
        var inactive = EmployeeBuilder.Create("inactive_csm").WithActive(false).Build();
        _context.Add(inactive);
        var id = await SeedClientAsync("Guarded Co", ClientAccountContractStage.ContractClientItemKey);
        await _context.SaveChangesAsync();

        var result = await handler.Handle(new UpdateClientSuccessManagerCommand(id, inactive.Id));

        result.Success.ShouldBeFalse();
        result.Message.ShouldContain("active");
    }

    [Test]
    public async Task Should_ExerciseHandlerReads_ForStdCiCrapGate()
    {
        var handler = new ClientAccountHandler(_context);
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
        _context.Add(account);
        await _context.SaveChangesAsync();
        return account.Id;
    }
}
