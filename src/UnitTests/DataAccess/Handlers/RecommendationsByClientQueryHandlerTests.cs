using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Handlers;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Microsoft.Data.Sqlite;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess.Handlers;

[TestFixture]
public class RecommendationsByClientQueryHandlerTests
{
    private string _dbPath = null!;
    private DataContext _context = null!;
    private RecommendationsByClientQueryHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"recbyclient_{Guid.NewGuid():N}.db");
        _context = new DataContext(new FileDbConfig($"Data Source={_dbPath}"));
        _context.Database.EnsureCreated();
        _handler = new RecommendationsByClientQueryHandler(_context);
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
    public async Task Should_ReturnOnlyMatchingClient_When_FilteredByClientName()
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

        var acmeRec = new AssessmentRecommendation
        {
            AssessmentId = acmeAssessment.Id,
            Pillar = "Delivery",
            Title = "Acme recommendation",
            CreatedDate = DateTime.UtcNow.AddDays(-1)
        };
        var otherRec = new AssessmentRecommendation
        {
            AssessmentId = otherAssessment.Id,
            Pillar = "Delivery",
            Title = "Other recommendation",
            CreatedDate = DateTime.UtcNow
        };
        _context.AddRange(acmeRec, otherRec);
        await _context.SaveChangesAsync();

        var result = await _handler.Handle(new RecommendationsByClientQuery("Acme Corp"));

        result.Count.ShouldBe(1);
        result[0].Client.ShouldBe("Acme Corp");
        result[0].Title.ShouldBe("Acme recommendation");
    }
}