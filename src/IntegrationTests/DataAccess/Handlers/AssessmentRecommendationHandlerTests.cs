using ClearMeasure.Bootcamp.Core;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.StateCommands;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess;
using ClearMeasure.Bootcamp.DataAccess.Handlers;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using Microsoft.Data.Sqlite;
using Shouldly;

namespace ClearMeasure.Bootcamp.IntegrationTests.DataAccess.Handlers;

/// <summary>
/// Covers the Gherkin: an open assessment (Draft or Active) plus a library recommendation, when the item is
/// added, lists a derived recommendation starting in Draft. Uses a fresh SQLite database per test so it does not
/// depend on the shared integration schema and exercises the real handler against a real database.
/// </summary>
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
        SqliteSchemaUpgrade.EnsureCreatedAndUpgraded(_context);
        _handler = new AssessmentRecommendationHandler(_context, TimeProvider.System);
    }

    [TearDown]
    public async Task TearDown()
    {
        await _context.DisposeAsync();
        SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath)) File.Delete(_dbPath);
    }

    [Test]
    public async Task ShouldAddLibraryItem_AndListDerivedDraftRecommendation()
    {
        var assessment = await SeedAssessment(status: AssessmentStatus.Draft);
        var library = await SeedLibraryItem();

        var result = await _handler.Handle(new AddLibraryRecommendationToAssessmentCommand(assessment.Id, library.Id));

        result.Succeeded.ShouldBeTrue(result.Message);
        result.RecommendationId.ShouldNotBeNull();

        var listed = (await _handler.Handle(new AssessmentRecommendationsQuery(assessment.Id))).ShouldHaveSingleItem();
        listed.Id.ShouldBe(result.RecommendationId.Value);
        listed.Pillar.ShouldBe(library.Pillar);
        listed.Title.ShouldBe(library.Title);
        listed.Body.ShouldBe(library.Body);
        listed.LibraryRecommendationId.ShouldBe(library.Id);
        listed.Status.ShouldBe(RecommendationStatus.Draft);
    }

    [Test]
    public async Task ShouldAddLibraryItem_WhenAssessmentIsActive()
    {
        var assessment = await SeedAssessment(status: AssessmentStatus.Active);
        var library = await SeedLibraryItem();

        var result = await _handler.Handle(new AddLibraryRecommendationToAssessmentCommand(assessment.Id, library.Id));

        result.Succeeded.ShouldBeTrue(result.Message);
        ((await _handler.Handle(new AssessmentRecommendationsQuery(assessment.Id))).ShouldHaveSingleItem())
            .Status.ShouldBe(RecommendationStatus.Draft);
    }

    [Test]
    public async Task ShouldFailWithoutWriting_WhenAssessmentIsClosed()
    {
        var assessment = await SeedAssessment(status: AssessmentStatus.Closed);
        var library = await SeedLibraryItem();

        var result = await _handler.Handle(new AddLibraryRecommendationToAssessmentCommand(assessment.Id, library.Id));

        result.Succeeded.ShouldBeFalse();
        result.RecommendationId.ShouldBeNull();
        result.Message.ShouldContain("closed");
        (await _handler.Handle(new AssessmentRecommendationsQuery(assessment.Id))).ShouldBeEmpty();
    }

    [Test]
    public async Task ShouldFail_WhenAssessmentDoesNotExist()
    {
        var library = await SeedLibraryItem();

        var result = await _handler.Handle(new AddLibraryRecommendationToAssessmentCommand(Guid.NewGuid(), library.Id));

        result.Succeeded.ShouldBeFalse();
        result.Message.ShouldContain("not found");
    }

    [Test]
    public async Task ShouldPersistImplementationStatus_WhenAcceptedRecommendationExists()
    {
        var recommendation = await SeedAcceptedRecommendation();

        var result = await _handler.Handle(
            new SetImplementationStatusCommand(recommendation, ImplementationStatus.InProgress, new Employee()));

        result.Recommendation.Id.ShouldBe(recommendation.Id);
        result.ImplementationStatus.ShouldBe(ImplementationStatus.InProgress);
        result.Recommendation.Implementation!.Status.ShouldBe(ImplementationStatus.InProgress);
    }

    [Test]
    public async Task ShouldSupersedePrior_WhenReplacementExists()
    {
        var assessment = await SeedAssessment(status: AssessmentStatus.Active);
        var prior = await SeedRecommendation(assessment, "Prior");
        var replacement = await SeedRecommendation(assessment, "Replacement");

        await _handler.Handle(new SupersedeAssessmentRecommendationCommand(prior.Id, replacement.Id));

        (await _context.Set<AssessmentRecommendation>().FindAsync(prior.Id))!
            .Current.ShouldBeFalse();
        (await _context.Set<AssessmentRecommendation>().FindAsync(prior.Id))!
            .SupersededById.ShouldBe(replacement.Id);
        (await _handler.Handle(new AssessmentRecommendationsQuery(assessment.Id)))
            .ShouldHaveSingleItem()
            .Id.ShouldBe(replacement.Id);
    }

    [Test]
    public async Task Should_FilterDashboardByLifecycle_When_LifecycleKeySet()
    {
        var assessment = await SeedAssessment(status: AssessmentStatus.Active);
        var accepted = await SeedRecommendation(assessment, "Accepted item");
        accepted.ChangeStatus(RecommendationStatus.Accepted);
        accepted.StartImplementation();
        _context.Update(accepted);
        await _context.SaveChangesAsync();

        var result = await _handler.Handle(new AssessmentRecommendationDashboardQuery
        {
            LifecycleKey = RecommendationStatus.Accepted.Key
        });

        result.ShouldHaveSingleItem().Title.ShouldBe("Accepted item");
    }

    [Test]
    public async Task Should_ListStaleRecommendations_When_PastThreshold()
    {
        var assessment = await SeedAssessment(status: AssessmentStatus.Active);
        var staleAt = DateTime.UtcNow.AddDays(-40);
        var recommendation = new AssessmentRecommendation
        {
            Pillar = "Delivery",
            Title = "Stale item",
            AssessmentId = assessment.Id,
            Status = RecommendationStatus.Recommended,
            CreatedDate = staleAt
        };
        _context.Add(recommendation);
        await _context.SaveChangesAsync();

        var result = await _handler.Handle(new StaleAssessmentRecommendationsQuery());

        result.ShouldHaveSingleItem().Title.ShouldBe("Stale item");
        result[0].IsStale(DateTime.UtcNow).ShouldBeTrue();
    }

    [Test]
    public async Task Should_FilterDashboardByImplementation_When_ImplementationKeySet()
    {
        var assessment = await SeedAssessment(status: AssessmentStatus.Active);
        var inProgress = await SeedRecommendation(assessment, "In progress");
        inProgress.ChangeStatus(RecommendationStatus.Accepted);
        inProgress.StartImplementation();
        inProgress.SetImplementationStatus(ImplementationStatus.InProgress);
        var notStarted = await SeedRecommendation(assessment, "Not started");
        notStarted.ChangeStatus(RecommendationStatus.Accepted);
        notStarted.StartImplementation();
        _context.UpdateRange(inProgress, notStarted);
        await _context.SaveChangesAsync();

        var result = await _handler.Handle(new AssessmentRecommendationDashboardQuery
        {
            ImplementationKey = ImplementationStatus.InProgress.Key
        });

        result.ShouldHaveSingleItem().Title.ShouldBe("In progress");
    }

    [Test]
    public async Task ShouldFail_WhenLibraryItemDoesNotExist()
    {
        var assessment = await SeedAssessment(status: AssessmentStatus.Draft);

        var result = await _handler.Handle(new AddLibraryRecommendationToAssessmentCommand(assessment.Id, Guid.NewGuid()));

        result.Succeeded.ShouldBeFalse();
        result.Message.ShouldContain("not found");
    }

    private async Task<Assessment> SeedAssessment(AssessmentStatus status)
    {
        var client = new ClientAccount { Name = "Client", CreatedDate = DateTime.UtcNow };
        var assessment = new Assessment
        {
            Client = client,
            Title = "Assessment",
            Status = status,
            CreatedDate = DateTime.UtcNow
        };
        _context.AddRange(client, assessment);
        await _context.SaveChangesAsync();
        return assessment;
    }

    private async Task<AssessmentRecommendation> SeedRecommendation(Assessment assessment, string title)
    {
        var recommendation = new AssessmentRecommendation
        {
            Pillar = "Delivery",
            Title = title,
            AssessmentId = assessment.Id,
            Status = RecommendationStatus.Draft
        };
        _context.Add(recommendation);
        await _context.SaveChangesAsync();
        return recommendation;
    }

    private async Task<AssessmentRecommendation> SeedAcceptedRecommendation()
    {
        var assessment = await SeedAssessment(status: AssessmentStatus.Active);
        var recommendation = new AssessmentRecommendation
        {
            Pillar = "Delivery",
            Title = "Test",
            AssessmentId = assessment.Id,
            Status = RecommendationStatus.Accepted
        };
        recommendation.StartImplementation();
        assessment.Recommendations.Add(recommendation);
        _context.Add(recommendation);
        await _context.SaveChangesAsync();
        return recommendation;
    }

    private async Task<Recommendation> SeedLibraryItem()
    {
        var owner = EmployeeBuilder.Create("lib_owner").WithLastName("!libowner").Build();
        _context.Add(owner);
        await _context.SaveChangesAsync();

        var library = new Recommendation
        {
            LibraryId = $"P1-{Random.Shared.Next(100, 1000):000}",
            Pillar = "P1",
            Title = "Library item",
            Body = "Details.",
            RecordOwnerId = owner.Id,
        };
        _context.Add(library);
        await _context.SaveChangesAsync();
        return library;
    }
}
