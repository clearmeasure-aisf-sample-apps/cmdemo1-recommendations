using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Handlers;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using ClearMeasure.Bootcamp.UnitTests.UI.Client.Authentication;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess.Handlers;

[TestFixture]
public class ReferenceListHandlerTests : SqliteDataContextFixture
{
    [Test]
    public async Task Should_ReturnPillarRowsInSortOrder_When_ReferenceListQueryRequestsPillars()
    {
        var handler = new ReferenceListHandler(Context, new StubUserSession());

        var pillars = (await handler.Handle(new ReferenceListQuery(ReferenceListKeys.Pillar)))
            .Select(row => row.DisplayLabel)
            .ToArray();

        pillars.ShouldBe(["Pillar 1", "Pillar 2", "Pillar 3", "Pillar 4", "Pillar 5"]);
    }

    [Test]
    public async Task Should_UpdatePillarDisplayLabel_When_AdministratorRenames()
    {
        var admin = EmployeeBuilder.Create("ref_admin").WithProfile(UserProfile.Administrator).Build();
        var handler = new ReferenceListHandler(Context, new StubUserSession(admin));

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
        var handler = new ReferenceListHandler(Context, new StubUserSession(admin));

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
        Context.Add(admin);
        await Context.SaveChangesAsync();
        var sessionAdmin = EmployeeBuilder.Create(admin.UserName).WithId(adminId).WithProfile(UserProfile.Administrator).Build();
        var libraryId = $"P1-{Random.Shared.Next(100, 999):000}";
        var create = await new CreateRecommendationHandler(Context, new StubUserSession(sessionAdmin))
            .Handle(new CreateRecommendationCommand(libraryId, "P1", new RecommendationLibraryItemContent("Title")));
        create.Succeeded.ShouldBeTrue();
        (await new UpdateRecommendationHandler(Context, new StubUserSession(sessionAdmin))
            .Handle(new UpdateRecommendationCommand(create.Id!.Value, new RecommendationLibraryItemContent("Revised", Active: false))))
            .Succeeded.ShouldBeTrue();
        (await new UpdateRecommendationHandler(Context, new StubUserSession(sessionAdmin))
            .Handle(new UpdateRecommendationCommand(Guid.NewGuid(), new RecommendationLibraryItemContent("Missing"))))
            .Succeeded.ShouldBeFalse();
    }
}
