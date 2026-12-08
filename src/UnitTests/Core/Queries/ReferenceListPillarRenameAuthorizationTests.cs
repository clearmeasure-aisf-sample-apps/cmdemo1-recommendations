using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class ReferenceListPillarRenameAuthorizationTests
{
    [Test]
    public void Should_DenyRename_When_ListIsNotPillar()
    {
        var command = new UpdateReferenceListItemLabelCommand(ReferenceListKeys.Priority, "High", "Urgent");
        var admin = EmployeeBuilder.Create("admin").WithProfile(UserProfile.Administrator).Build();

        var denied = ReferenceListPillarRenameAuthorization.TryGetListDeniedResult(command);
        denied.ShouldNotBeNull();
        denied.Succeeded.ShouldBeFalse();
        denied.Message.ShouldContain("pillar");

        denied = ReferenceListPillarRenameAuthorization.TryGetDeniedResult(command, admin);

        denied.ShouldNotBeNull();
        denied.Succeeded.ShouldBeFalse();
        denied.Message.ShouldContain("pillar");
    }

    [Test]
    public void Should_DenyRename_When_UserIsNotAdministrator()
    {
        var command = new UpdateReferenceListItemLabelCommand(ReferenceListKeys.Pillar, "P1", "Renamed");
        var standard = EmployeeBuilder.Create("std").WithProfile(UserProfile.Standard).Build();

        var denied = ReferenceListPillarRenameAuthorization.TryGetUserDeniedResult(standard);
        denied.ShouldNotBeNull();
        denied.Message.ShouldContain("administrators");

        denied = ReferenceListPillarRenameAuthorization.TryGetDeniedResult(command, standard);

        denied.ShouldNotBeNull();
        denied.Message.ShouldContain("administrators");
    }

    [Test]
    public void Should_AllowRename_When_AdministratorTargetsPillarList()
    {
        var command = new UpdateReferenceListItemLabelCommand(ReferenceListKeys.Pillar, "P1", "Renamed");
        var admin = EmployeeBuilder.Create("admin").WithProfile(UserProfile.Administrator).Build();

        ReferenceListPillarRenameAuthorization.TryGetListDeniedResult(command).ShouldBeNull();
        ReferenceListPillarRenameAuthorization.TryGetUserDeniedResult(admin).ShouldBeNull();
        ReferenceListPillarRenameAuthorization.TryGetDeniedResult(command, admin).ShouldBeNull();
    }

    [Test]
    public void Should_DenyRename_When_CurrentUserIsMissing()
    {
        ReferenceListPillarRenameAuthorization.TryGetUserDeniedResult(null).ShouldNotBeNull();
    }
}
