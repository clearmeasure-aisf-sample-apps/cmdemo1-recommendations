using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.StateCommands;
using ClearMeasure.Bootcamp.DataAccess.Handlers;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using Microsoft.Data.Sqlite;
using Shouldly;

namespace ClearMeasure.Bootcamp.IntegrationTests.DataAccess.Handlers;

/// <summary>
/// Persists implementation-status changes for accepted assessment recommendations (#6).
/// </summary>
[TestFixture]
public class SetImplementationStatusCommandHandlerTests
{
    private string _dbPath = null!;
    private DataContext _context = null!;
    private SetImplementationStatusCommandHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"implstatus_{Guid.NewGuid():N}.db");
        _context = new DataContext(new FileDbConfig($"Data Source={_dbPath}"));
        _context.Database.EnsureCreated();
        _handler = new SetImplementationStatusCommandHandler(_context);
    }

    [TearDown]
    public async Task TearDown()
    {
        await _context.DisposeAsync();
        SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath)) File.Delete(_dbPath);
    }

    [Test]
    public async Task ShouldPersistInProgress_WhenAcceptedRecommendationExists()
    {
        var recommendation = await SeedAcceptedRecommendation();

        var result = await _handler.Handle(
            new SetImplementationStatusCommand(recommendation, ImplementationStatus.InProgress, new Employee()),
            CancellationToken.None);

        result.ImplementationStatus.ShouldBe(ImplementationStatus.InProgress);
        (await _context.Set<AssessmentRecommendation>().FindAsync(recommendation.Id))!
            .Status.ShouldBe(RecommendationStatus.Accepted);
    }

    private async Task<AssessmentRecommendation> SeedAcceptedRecommendation()
    {
        var client = new ClientAccount { Name = "Client", CreatedDate = DateTime.UtcNow };
        var assessment = new Assessment
        {
            Client = client,
            Title = "Assessment",
            Status = AssessmentStatus.Active,
            CreatedDate = DateTime.UtcNow
        };
        var recommendation = new AssessmentRecommendation
        {
            Pillar = "Delivery",
            Title = "Test",
            AssessmentId = assessment.Id,
            Status = RecommendationStatus.Accepted
        };
        recommendation.StartImplementation();
        assessment.Recommendations.Add(recommendation);
        _context.AddRange(client, assessment, recommendation);
        await _context.SaveChangesAsync();
        return recommendation;
    }
}
