using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Handlers;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using ClearMeasure.Bootcamp.UnitTests.Acceptance;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using ClearMeasure.Bootcamp.UnitTests.UI.Client.Authentication;
using Shouldly;

namespace ClearMeasure.Bootcamp.IntegrationTests.DataAccess;

[TestFixture]
public class ReferenceListHandlerTests
{
    [Test]
    public async Task Should_ReturnPillarLabels_InSortOrder_When_ReferenceListQueryHandled()
    {
        var handler = new ReferenceListHandler(TestHost.GetRequiredService<DataContext>(), new StubUserSession());
        var pillars = (await handler.Handle(new ReferenceListQuery(ReferenceListKeys.Pillar)))
            .Select(row => row.DisplayLabel)
            .ToArray();

        pillars.ShouldBe(["Pillar 1", "Pillar 2", "Pillar 3", "Pillar 4", "Pillar 5"]);
    }

    [Test]
    public async Task Should_UpdatePillarDisplayLabel_WithoutChangingItemKey_When_AdministratorRenames()
    {
        var admin = EmployeeBuilder.Create(TestData.UserName("ref_admin"))
            .WithProfile(UserProfile.Administrator)
            .WithLastName("!refadmin")
            .Build();
        var handler = new ReferenceListHandler(
            TestHost.GetRequiredService<DataContext>(),
            new StubUserSession(admin));
        var result = await handler.Handle(new UpdateReferenceListItemLabelCommand(
            ReferenceListKeys.Pillar,
            "P1",
            "Architecture Pillar"));

        result.Succeeded.ShouldBeTrue(result.Message);
        var pillar = (await handler.Handle(new ReferenceListQuery(ReferenceListKeys.Pillar))).First(row => row.ItemKey == "P1");
        pillar.ItemKey.ShouldBe("P1");
        pillar.DisplayLabel.ShouldBe("Architecture Pillar");
    }

    [Test]
    public async Task Should_RefusePillarRename_When_UserIsNotAdministrator()
    {
        var standard = EmployeeBuilder.Create(TestData.UserName("ref_std"))
            .WithProfile(UserProfile.Standard)
            .WithLastName("!refstd")
            .Build();
        var handler = new ReferenceListHandler(
            TestHost.GetRequiredService<DataContext>(),
            new StubUserSession(standard));

        var result = await handler.Handle(new UpdateReferenceListItemLabelCommand(
            ReferenceListKeys.Pillar,
            "P2",
            "Renamed"));

        result.Succeeded.ShouldBeFalse();
        result.Message.ShouldContain("administrators");
    }

    [Test]
    public async Task Should_RefuseRename_When_ListIsNotPillar()
    {
        var admin = EmployeeBuilder.Create(TestData.UserName("ref_admin2"))
            .WithProfile(UserProfile.Administrator)
            .Build();
        var handler = new ReferenceListHandler(
            TestHost.GetRequiredService<DataContext>(),
            new StubUserSession(admin));

        var result = await handler.Handle(new UpdateReferenceListItemLabelCommand(
            ReferenceListKeys.Priority,
            "High",
            "Urgent"));

        result.Succeeded.ShouldBeFalse();
        result.Message.ShouldContain("pillar");
    }

    [Test]
    public async Task Should_RefuseRename_When_ItemKeyIsMissing()
    {
        var admin = EmployeeBuilder.Create(TestData.UserName("ref_admin3"))
            .WithProfile(UserProfile.Administrator)
            .Build();
        var handler = new ReferenceListHandler(
            TestHost.GetRequiredService<DataContext>(),
            new StubUserSession(admin));

        var result = await handler.Handle(new UpdateReferenceListItemLabelCommand(
            ReferenceListKeys.Pillar,
            "Missing",
            "Ghost"));

        result.Succeeded.ShouldBeFalse();
        result.Message.ShouldContain("not found");
    }
}
