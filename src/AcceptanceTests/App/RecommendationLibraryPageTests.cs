using ClearMeasure.Bootcamp.UI.Shared;
using ClearMeasure.Bootcamp.UI.Shared.Pages;

namespace ClearMeasure.Bootcamp.AcceptanceTests.App;

[TestFixture]
public class RecommendationLibraryPageTests : AppAcceptanceTestBase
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
    public async Task ShouldShowLibraryIdField_When_AdminOpensNewItem()
    {
        await LoginAsCurrentUser();
        await Page.GotoAsync("/recommendations/library/new");

        await Expect(Page.GetByTestId(nameof(RecommendationLibraryEdit.Elements.LibraryId))).ToBeVisibleAsync();
    }

    [Test]
    public async Task ShouldHideNewLibraryItem_When_UserIsNotAdministrator()
    {
        await LoginAsCurrentUser();
        await Page.GotoAsync("/recommendations/library");

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Recommendation Library" })).ToBeVisibleAsync();
        await Expect(Page.GetByTestId(nameof(RecommendationLibrary.Elements.NewLibraryItem)))
            .ToHaveCountAsync(0);
    }
}
