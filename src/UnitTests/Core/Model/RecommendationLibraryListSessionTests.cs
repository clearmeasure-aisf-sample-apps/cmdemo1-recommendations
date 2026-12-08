using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using ClearMeasure.Bootcamp.UnitTests.UI.Client.Authentication;
using ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

public class RecommendationLibraryListSessionTests
{
    [Test]
    public async Task LoadAsync_Should_ReturnUnavailable_When_FeatureDisabled()
    {
        var bus = new StubBusRecommendationLibrary();
        var state = await RecommendationLibraryListSession.LoadAsync(
            featureEnabled: false,
            new StubUserSession(EmployeeBuilder.Create("u").Build()),
            bus);

        state.Unavailable.ShouldBeTrue();
        state.Groups.ShouldBeNull();
    }

    [Test]
    public async Task LoadAsync_Should_ReturnGroups_When_FeatureEnabled()
    {
        var bus = new StubBusRecommendationLibrary();
        var admin = EmployeeBuilder.Create("a").WithProfile(UserProfile.Administrator).Build();
        var state = await RecommendationLibraryListSession.LoadAsync(
            featureEnabled: true,
            new StubUserSession(admin),
            bus);

        state.Unavailable.ShouldBeFalse();
        state.CanEdit.ShouldBeTrue();
        state.Groups.ShouldNotBeNull();
        state.Groups!.Count.ShouldBeGreaterThan(0);
    }
}
