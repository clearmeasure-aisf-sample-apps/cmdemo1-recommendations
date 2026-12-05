using ClearMeasure.Bootcamp.Core;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Validation;
using ClearMeasure.Bootcamp.DataAccess.Handlers;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess.Handlers;

[TestFixture]
public class AssessmentQueryHandlerTests
{
    private string _dbPath = null!;
    private DataContext _context = null!;
    private AssessmentQueryHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"assess_{Guid.NewGuid():N}.db");
        _context = new DataContext(new FileDbConfig($"Data Source={_dbPath}"));
        _context.Database.EnsureCreated();
        _handler = new AssessmentQueryHandler(_context, TimeProvider.System,
            new CreateAssessmentCommandShapeRules(new CreateAssessmentCommandValidator()));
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
    public async Task Should_ReturnAssessmentsForClient_When_ListedByClient()
    {
        var client = new ClientAccount { Name = "Alice", CreatedDate = DateTime.UtcNow };
        _context.Add(client);
        await _context.SaveChangesAsync();

        var a1 = new Assessment { Client = client, Title = "First", Status = AssessmentStatus.Draft, CreatedDate = DateTime.UtcNow };
        var a2 = new Assessment { Client = client, Title = "Second", Status = AssessmentStatus.Active, CreatedDate = DateTime.UtcNow.AddDays(1) };
        _context.AddRange(a1, a2);
        await _context.SaveChangesAsync();

        var otherClient = new ClientAccount { Name = "Bob", CreatedDate = DateTime.UtcNow };
        _context.Add(otherClient);
        await _context.SaveChangesAsync();
        var a3 = new Assessment { Client = otherClient, Title = "Other", Status = AssessmentStatus.Draft, CreatedDate = DateTime.UtcNow };
        _context.Add(a3);
        await _context.SaveChangesAsync();

        var result = await _handler.Handle(new AssessmentsByClientQuery(client.Id));

        result.Length.ShouldBe(2);
        result.Select(a => a.Title).OrderBy(t => t, StringComparer.Ordinal).ShouldBe(["First", "Second"]);
    }

    [Test]
    public async Task Should_ReturnOnlyMatchingClient_When_RecommendationsListedByClientName()
    {
        var acme = new ClientAccount { Name = "Acme Corp", CreatedDate = DateTime.UtcNow };
        var other = new ClientAccount { Name = "Other Inc", CreatedDate = DateTime.UtcNow };
        _context.AddRange(acme, other);
        await _context.SaveChangesAsync();

        var acmeAssessment = new Assessment
        {
            Client = acme,
            Title = "Acme assessment",
            Status = AssessmentStatus.Active,
            CreatedDate = DateTime.UtcNow
        };
        var otherAssessment = new Assessment
        {
            Client = other,
            Title = "Other assessment",
            Status = AssessmentStatus.Active,
            CreatedDate = DateTime.UtcNow
        };
        _context.AddRange(acmeAssessment, otherAssessment);
        await _context.SaveChangesAsync();

        _context.AddRange(
            new AssessmentRecommendation
            {
                AssessmentId = acmeAssessment.Id,
                Pillar = "Delivery",
                Title = "Acme recommendation",
                CreatedDate = DateTime.UtcNow.AddDays(-1)
            },
            new AssessmentRecommendation
            {
                AssessmentId = otherAssessment.Id,
                Pillar = "Delivery",
                Title = "Other recommendation",
                CreatedDate = DateTime.UtcNow
            });
        await _context.SaveChangesAsync();

        var result = await _handler.Handle(new RecommendationsByClientQuery("Acme Corp"));

        result.Count.ShouldBe(1);
        result[0].Client.ShouldBe("Acme Corp");
        result[0].Title.ShouldBe("Acme recommendation");
    }

    [Test]
    public async Task Should_ReturnNull_When_AssessmentNotFound()
    {
        var client = new ClientAccount { Name = "Alice", CreatedDate = DateTime.UtcNow };
        _context.Add(client);
        await _context.SaveChangesAsync();

        var result = await _handler.Handle(new AssessmentByIdQuery(Guid.NewGuid()));

        result.ShouldBeNull();
    }

    [Test]
    public async Task Should_ReturnAssessmentWithClient_When_FoundById()
    {
        var client = new ClientAccount { Name = "Alice", CreatedDate = DateTime.UtcNow };
        _context.Add(client);
        await _context.SaveChangesAsync();

        var assessment = ObjectMother.Assessment(client, "Detail", AssessmentStatus.Active);
        _context.Add(assessment);
        await _context.SaveChangesAsync();

        var result = await _handler.Handle(new AssessmentByIdQuery(assessment.Id));

        result.ShouldNotBeNull();
        result.Title.ShouldBe("Detail");
        result.Client!.Name.ShouldBe("Alice");
    }

    [Test]
    public async Task Should_CreateAssessment_When_ValidCommand()
    {
        var client = new ClientAccount { Name = "Alice", CreatedDate = DateTime.UtcNow };
        _context.Add(client);
        await _context.SaveChangesAsync();

        var command = new CreateAssessmentCommand(client.Id, "New Assessment", "Description here");
        var result = await _handler.Handle(command);

        result.Succeeded.ShouldBeTrue();
        result.Id.ShouldNotBeNull();

        var loaded = await _handler.Handle(new AssessmentByIdQuery(result.Id ?? Guid.Empty));
        loaded!.Title.ShouldBe("New Assessment");
        loaded.Description.ShouldBe("Description here");
    }

    [Test]
    public async Task Should_ReturnFailed_When_TitleIsEmpty()
    {
        var client = new ClientAccount { Name = "Alice", CreatedDate = DateTime.UtcNow };
        _context.Add(client);
        await _context.SaveChangesAsync();

        var command = new CreateAssessmentCommand(client.Id, "", null);
        var result = await _handler.Handle(command);

        result.Succeeded.ShouldBeFalse();
        result.Message.ShouldNotBeEmpty();
        result.Id.ShouldBeNull();
    }

    [Test]
    public async Task Should_ReturnFailed_When_ClientNotFound()
    {
        var command = new CreateAssessmentCommand(Guid.NewGuid(), "Title", null);
        var result = await _handler.Handle(command);

        result.Succeeded.ShouldBeFalse();
        result.Id.ShouldBeNull();
    }
}
