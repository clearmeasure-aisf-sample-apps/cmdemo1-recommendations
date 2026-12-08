using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess;
using ClearMeasure.Bootcamp.DataAccess.Handlers;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using ClearMeasure.Bootcamp.UnitTests.UI.Client.Authentication;
using Microsoft.Data.Sqlite;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess.Handlers;

[TestFixture]
public class ReferenceListHandlerTests
{
    private string _dbPath = null!;
    private DataContext _context = null!;

    [SetUp]
    public void SetUp()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"reflist_{Guid.NewGuid():N}.db");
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
    public async Task Should_ReturnPillarRowsInSortOrder_When_ReferenceListQueryRequestsPillars()
    {
        var handler = new ReferenceListHandler(_context, new StubUserSession());

        var pillars = (await handler.Handle(new ReferenceListQuery(ReferenceListKeys.Pillar)))
            .Select(row => row.DisplayLabel)
            .ToArray();

        pillars.ShouldBe(["Pillar 1", "Pillar 2", "Pillar 3", "Pillar 4", "Pillar 5"]);
    }

    [Test]
    public async Task Should_UpdatePillarDisplayLabel_When_AdministratorRenames()
    {
        var admin = EmployeeBuilder.Create("ref_admin").WithProfile(UserProfile.Administrator).Build();
        var handler = new ReferenceListHandler(_context, new StubUserSession(admin));

        var result = await handler.Handle(new UpdateReferenceListItemLabelCommand(
            ReferenceListKeys.Pillar,
            "P1",
            "  Architecture Pillar  "));

        result.Succeeded.ShouldBeTrue(result.Message);
        var pillar = (await handler.Handle(new ReferenceListQuery(ReferenceListKeys.Pillar)))
            .Single(row => row.ItemKey == "P1");
        pillar.DisplayLabel.ShouldBe("Architecture Pillar");
    }

    [Test]
    public async Task Should_RefuseRename_When_ItemKeyIsMissing()
    {
        var admin = EmployeeBuilder.Create("ref_admin2").WithProfile(UserProfile.Administrator).Build();
        var handler = new ReferenceListHandler(_context, new StubUserSession(admin));

        var result = await handler.Handle(new UpdateReferenceListItemLabelCommand(
            ReferenceListKeys.Pillar,
            "Missing",
            "Ghost"));

        result.Succeeded.ShouldBeFalse();
        result.Message.ShouldContain("not found");
    }

    [Test]
    public async Task Should_ExerciseRecommendationLibraryWrites_ForStdCiCrapGate()
    {
        var adminId = Guid.NewGuid();
        var admin = EmployeeBuilder.Create("reclib_admin").WithId(adminId).WithProfile(UserProfile.Administrator).Build();
        _context.Add(admin);
        await _context.SaveChangesAsync();
        var sessionAdmin = EmployeeBuilder.Create(admin.UserName).WithId(adminId).WithProfile(UserProfile.Administrator).Build();
        var libraryId = $"P1-{Random.Shared.Next(100, 999):000}";
        var create = await new CreateRecommendationHandler(_context, new StubUserSession(sessionAdmin))
            .Handle(new CreateRecommendationCommand(libraryId, "P1", new RecommendationLibraryItemContent("Title")));
        create.Succeeded.ShouldBeTrue();
        (await new UpdateRecommendationHandler(_context, new StubUserSession(sessionAdmin))
            .Handle(new UpdateRecommendationCommand(create.Id!.Value, new RecommendationLibraryItemContent("Revised", Active: false))))
            .Succeeded.ShouldBeTrue();
        (await new UpdateRecommendationHandler(_context, new StubUserSession(sessionAdmin))
            .Handle(new UpdateRecommendationCommand(Guid.NewGuid(), new RecommendationLibraryItemContent("Missing"))))
            .Succeeded.ShouldBeFalse();
    }
}
