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
    public async Task Should_ResolveHandlerFromTestHost_When_PillarQueryRuns()
    {
        var handler = new ReferenceListHandler(TestHost.GetRequiredService<DataContext>(), new StubUserSession());
        var count = (await handler.Handle(new ReferenceListQuery(ReferenceListKeys.Pillar))).Length;
        count.ShouldBe(5);
    }

    [Test]
    public async Task Should_PersistPillarRename_When_AdministratorUpdatesThroughTestHostDatabase()
    {
        var admin = EmployeeBuilder.Create(TestData.UserName("ref_host_admin"))
            .WithProfile(UserProfile.Administrator)
            .WithLastName("!refhost")
            .Build();
        var handler = new ReferenceListHandler(
            TestHost.GetRequiredService<DataContext>(),
            new StubUserSession(admin));

        var result = await handler.Handle(new UpdateReferenceListItemLabelCommand(
            ReferenceListKeys.Pillar,
            "P3",
            "Security Pillar"));

        result.Succeeded.ShouldBeTrue(result.Message);
        var label = (await handler.Handle(new ReferenceListQuery(ReferenceListKeys.Pillar)))
            .Single(row => row.ItemKey == "P3")
            .DisplayLabel;
        label.ShouldBe("Security Pillar");
    }
}
