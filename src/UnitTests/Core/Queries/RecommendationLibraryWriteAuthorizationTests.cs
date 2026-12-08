using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class RecommendationLibraryWriteAuthorizationTests
{
    [Test]
    public void Should_DenyWrite_When_UserIsNotAdministrator()
    {
        var standard = EmployeeBuilder.Create("std").WithProfile(UserProfile.Standard).Build();

        RecommendationLibraryWriteAuthorization.TryGetDeniedResult(standard).ShouldNotBeNull();
    }

    [Test]
    public void Should_AllowWrite_When_UserIsAdministrator()
    {
        var admin = EmployeeBuilder.Create("admin").WithProfile(UserProfile.Administrator).Build();

        RecommendationLibraryWriteAuthorization.TryGetDeniedResult(admin).ShouldBeNull();
    }
}
