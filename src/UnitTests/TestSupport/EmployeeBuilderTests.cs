using ClearMeasure.Bootcamp.Core.Model;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.TestSupport;

[TestFixture]
public class EmployeeBuilderTests
{
    [Test]
    public void Should_SetProfile_When_WithProfileCalled()
    {
        var employee = EmployeeBuilder.Create()
            .WithProfile(UserProfile.Sales)
            .WithManagerId(null)
            .WithActive(true)
            .Build();

        employee.Profile.ShouldBe(UserProfile.Sales);
        employee.ManagerId.ShouldBeNull();
        employee.Active.ShouldBeTrue();
    }

    [Test]
    public void Should_ExposeEverySpecProfile_When_UserProfileEnumIsRead()
    {
        Enum.GetValues<UserProfile>().ShouldBe(
            [UserProfile.Administrator, UserProfile.Standard, UserProfile.Sales, UserProfile.ProjectManagers, UserProfile.NonSales],
            ignoreOrder: true);
    }
}
