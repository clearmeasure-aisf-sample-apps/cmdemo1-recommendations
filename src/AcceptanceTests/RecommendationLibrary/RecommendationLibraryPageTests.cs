using ClearMeasure.Bootcamp.UI.Shared;
using ClearMeasure.Bootcamp.UI.Shared.Pages;

namespace ClearMeasure.Bootcamp.AcceptanceTests.RecommendationLibrary;

[TestFixture]
public class RecommendationLibraryPageTests : AcceptanceTestBase
{
    [Test]
    public async Task ShouldNavigateToLibraryPageFromSidebar()
    {
        await LoginAsCurrentUser();

        var libraryLink = Page.GetByTestId(nameof(NavMenu.Elements.RecommendationLibrary));
        await Expect(libraryLink).ToBeVisibleAsync();

        await Click(nameof(NavMenu.Elements.RecommendationLibrary));
        await Page.WaitForURLAsync("**/recommendations/library");
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Recommendation Library" })).ToBeVisibleAsync();
    }

    [Test]
    public async Task ShouldHideNewLibraryItem_When_UserIsNotAdministrator()
    {
        await LoginAsCurrentUser();
        await Page.GotoAsync("/recommendations/library");

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Recommendation Library" })).ToBeVisibleAsync();
        await Expect(Page.GetByTestId(nameof(UI.Shared.Pages.RecommendationLibrary.Elements.NewLibraryItem)))
            .ToHaveCountAsync(0);
    }
}