using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Handlers;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess.Handlers;

[TestFixture]
public class AssessmentRecommendationHandlerTests
{
    private string _dbPath = null!;
    private DataContext _context = null!;
    private AssessmentRecommendationHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"assessrec_{Guid.NewGuid():N}.db");
        _context = new DataContext(new FileDbConfig($"Data Source={_dbPath}"));
        _context.Database.EnsureCreated();
        _handler = new AssessmentRecommendationHandler(_context);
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
    public async Task Should_ReturnFailed_When_AssessmentNotFound()
    {
        var client = new ClientAccount { Name = "Alice", CreatedDate = DateTime.UtcNow };
        _context.Add(client);
        await _context.SaveChangesAsync();

        var library = new Recommendation { Pillar = "Delivery", Title = "Lib Item" };
        _context.Add(library);
        await _context.SaveChangesAsync();

        var result = await _handler.Handle(new AddLibraryRecommendationToAssessmentCommand(Guid.NewGuid(), library.Id));

        result.Succeeded.ShouldBeFalse();
        result.Message.ShouldBe("Assessment not found.");
    }

    [Test]
    public async Task Should_ReturnFailed_When_AssessmentIsClosed()
    {
        var client = new ClientAccount { Name = "Alice", CreatedDate = DateTime.UtcNow };
        _context.Add(client);
        await _context.SaveChangesAsync();

        var assessment = new Assessment { Client = client, Title = "Closed", Status = AssessmentStatus.Closed, CreatedDate = DateTime.UtcNow };
        _context.Add(assessment);
        await _context.SaveChangesAsync();

        var library = new Recommendation { Pillar = "Delivery", Title = "Lib Item" };
        _context.Add(library);
        await _context.SaveChangesAsync();

        var result = await _handler.Handle(new AddLibraryRecommendationToAssessmentCommand(assessment.Id, library.Id));

        result.Succeeded.ShouldBeFalse();
        result.Message.ShouldBe("The assessment is closed and cannot receive recommendations.");
    }

    [Test]
    public async Task Should_ReturnFailed_When_LibraryNotFound()
    {
        var client = new ClientAccount { Name = "Alice", CreatedDate = DateTime.UtcNow };
        _context.Add(client);
        await _context.SaveChangesAsync();

        var assessment = new Assessment { Client = client, Title = "Open", Status = AssessmentStatus.Draft, CreatedDate = DateTime.UtcNow };
        _context.Add(assessment);
        await _context.SaveChangesAsync();

        var result = await _handler.Handle(new AddLibraryRecommendationToAssessmentCommand(assessment.Id, Guid.NewGuid()));

        result.Succeeded.ShouldBeFalse();
        result.Message.ShouldBe("Library recommendation not found.");
    }

    [Test]
    public async Task Should_AddRecommendation_When_AssessmentOpenAndLibraryExists()
    {
        var client = new ClientAccount { Name = "Alice", CreatedDate = DateTime.UtcNow };
        _context.Add(client);
        await _context.SaveChangesAsync();

        var assessment = new Assessment { Client = client, Title = "Open", Status = AssessmentStatus.Draft, CreatedDate = DateTime.UtcNow };
        _context.Add(assessment);
        await _context.SaveChangesAsync();

        var library = new Recommendation { Pillar = "Delivery", Title = "Lib Item", Body = "Details" };
        _context.Add(library);
        await _context.SaveChangesAsync();

        var result = await _handler.Handle(new AddLibraryRecommendationToAssessmentCommand(assessment.Id, library.Id));

        result.Succeeded.ShouldBeTrue();
        result.RecommendationId.ShouldNotBeNull();

        var items = await _handler.Handle(new AssessmentRecommendationsQuery(assessment.Id));
        items.Length.ShouldBe(1);
        items[0].Pillar.ShouldBe("Delivery");
        items[0].Title.ShouldBe("Lib Item");
        items[0].Body.ShouldBe("Details");
        items[0].Status.ShouldBe(RecommendationStatus.Draft);
    }
}
