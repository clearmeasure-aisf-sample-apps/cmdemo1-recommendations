using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Handlers;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using ClearMeasure.Bootcamp.IntegrationTests.TestSupport;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using ClearMeasure.Bootcamp.UnitTests.UI.Client.Authentication;
using Shouldly;

namespace ClearMeasure.Bootcamp.IntegrationTests.DataAccess.Handlers;

[TestFixture]
public class RecommendationHandlerTests
{
    private string _tag = "";
    private Employee _sessionAdmin = null!;

    [SetUp]
    public async Task SetUp()
    {
        _tag = TestData.Tag();
        var userName = TestData.UserName($"lib_admin_{_tag}");
        var adminId = Guid.NewGuid();
        var context = TestHost.GetRequiredService<DataContext>();
        context.Add(EmployeeBuilder.Create(userName)
            .WithId(adminId)
            .WithProfile(UserProfile.Administrator)
            .WithLastName($"!lib{_tag}")
            .Build());
        await context.SaveChangesAsync();
        _sessionAdmin = EmployeeBuilder.Create(userName)
            .WithId(adminId)
            .WithProfile(UserProfile.Administrator)
            .Build();
    }

    [Test]
    public async Task ShouldCreateLibraryItem_When_AdministratorSaves()
    {
        var title = $"Prefer small increments {_tag}";
        var libraryId = $"P1-{Random.Shared.Next(100, 1000):000}";
        var result = await AdminCreateHandler()
            .Handle(new CreateRecommendationCommand(
                libraryId,
                "P1",
                new RecommendationLibraryItemContent($"  {title}  ", "Details here.", "High")));

        result.Succeeded.ShouldBeTrue($"Expected success but got: {result.Message}");
        var recommendation = (await OwnRecommendations()).ShouldHaveSingleItem();
        recommendation.LibraryId.ShouldStartWith("P1-");
        recommendation.Pillar.ShouldBe("P1");
        recommendation.Title.ShouldBe(title);
        recommendation.DefaultPriority.ShouldBe("High");
        recommendation.Active.ShouldBeTrue();
    }

    [Test]
    public async Task ShouldRefuseCreate_When_UserIsNotAdministrator()
    {
        var standard = EmployeeBuilder.Create(TestData.UserName($"lib_std_{_tag}"))
            .WithProfile(UserProfile.Standard)
            .Build();
        var result = await CreateHandler(standard).Handle(new CreateRecommendationCommand(
            "P1-999", "P1", new RecommendationLibraryItemContent($"Nope {_tag}")));

        result.Succeeded.ShouldBeFalse();
        result.Message.ShouldContain("administrators");
    }

    [Test]
    public async Task ShouldUpdateLibraryItem_When_AdministratorSaves()
    {
        var libraryId = $"P1-{Random.Shared.Next(100, 1000):000}";
        var created = await AdminCreateHandler().Handle(new CreateRecommendationCommand(
            libraryId,
            "P1",
            new RecommendationLibraryItemContent($"Original {_tag}", "Body", "High")));
        created.Succeeded.ShouldBeTrue();

        var updated = await AdminUpdateHandler().Handle(new UpdateRecommendationCommand(
            created.Id!.Value,
            new RecommendationLibraryItemContent($"Revised {_tag}", "Revised body", "Low", false)));

        updated.Succeeded.ShouldBeTrue();
        var item = (await OwnRecommendations()).ShouldHaveSingleItem();
        item.Title.ShouldBe($"Revised {_tag}");
        item.DefaultPriority.ShouldBe("Low");
        item.Active.ShouldBeFalse();
    }

    [Test]
    public async Task ShouldRejectCreate_When_LibraryIdAlreadyExists()
    {
        var libraryId = $"P1-{Random.Shared.Next(100, 1000):000}";
        var first = await AdminCreateHandler().Handle(new CreateRecommendationCommand(
            libraryId,
            "P1",
            new RecommendationLibraryItemContent($"First {_tag}")));
        first.Succeeded.ShouldBeTrue();

        var second = await AdminCreateHandler().Handle(new CreateRecommendationCommand(
            libraryId,
            "P1",
            new RecommendationLibraryItemContent($"Duplicate {_tag}")));

        second.Succeeded.ShouldBeFalse();
        second.Message.ShouldNotBeNullOrWhiteSpace();
    }

    [Test]
    public async Task ShouldRejectCreate_When_TitleMissing()
    {
        var result = await AdminCreateHandler().Handle(new CreateRecommendationCommand(
            $"P1-{Random.Shared.Next(100, 1000):000}",
            "P1",
            new RecommendationLibraryItemContent("  ", null, null, true)));

        result.Succeeded.ShouldBeFalse();
    }

    [Test]
    public async Task ShouldRejectUpdate_When_RecommendationMissing()
    {
        var result = await AdminUpdateHandler().Handle(new UpdateRecommendationCommand(
            Guid.NewGuid(),
            new RecommendationLibraryItemContent($"Missing {_tag}")));

        result.Succeeded.ShouldBeFalse();
        result.Message.ShouldContain("not found");
    }

    [Test]
    public async Task ShouldRefuseDelete_WithInactiveGuidance()
    {
        var created = await AdminCreateHandler().Handle(new CreateRecommendationCommand(
            $"P2-{Random.Shared.Next(100, 1000):000}",
            "P2",
            new RecommendationLibraryItemContent($"Gone {_tag}")));
        var deleted = await AdminQueryHandler().Handle(new DeleteRecommendationCommand(created.Id!.Value));

        deleted.Succeeded.ShouldBeFalse();
        deleted.Message.ShouldContain("inactive");
        (await OwnRecommendations()).Length.ShouldBe(1);
    }

    private CreateRecommendationHandler AdminCreateHandler() => CreateHandler(_sessionAdmin);

    private UpdateRecommendationHandler AdminUpdateHandler() => UpdateHandler(_sessionAdmin);

    private RecommendationHandler AdminQueryHandler() => QueryHandler();

    private static CreateRecommendationHandler CreateHandler(Employee user) =>
        new(TestHost.GetRequiredService<DataContext>(), new StubUserSession(user));

    private static UpdateRecommendationHandler UpdateHandler(Employee user) =>
        new(TestHost.GetRequiredService<DataContext>(), new StubUserSession(user));

    private static RecommendationHandler QueryHandler() =>
        new(TestHost.GetRequiredService<DataContext>());

    private bool Owns(Recommendation recommendation) =>
        recommendation.Title.EndsWith(_tag, StringComparison.Ordinal);

    private async Task<Recommendation[]> OwnRecommendations()
    {
        var recommendations = await AdminQueryHandler().Handle(new RecommendationsQuery());
        return recommendations.Where(Owns).ToArray();
    }
}
