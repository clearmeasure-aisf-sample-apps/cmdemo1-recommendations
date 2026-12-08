using ClearMeasure.Bootcamp.UI.Shared.Pages;

namespace ClearMeasure.Bootcamp.AcceptanceTests.App;

[TestFixture]
public class OpportunityDetailPageTests : AppAcceptanceTestBase
{
    [Test]
    public async Task ShouldShowUnavailableOrPanel_When_RouteVisited()
    {
        await LoginAsCurrentUser();
        await Page.GotoAsync("/recommendations/opportunities/00000000-0000-0000-0000-000000000001");

        var unavailable = Page.GetByTestId(nameof(OpportunityDetailPage.Elements.Unavailable));
        var notFound = Page.GetByTestId(nameof(OpportunityDetailPage.Elements.NotFound));
        var basics = Page.GetByTestId(nameof(OpportunityDetailPage.Elements.BasicsSection));
        var loading = Page.GetByText("Loading...");
        await Expect(unavailable.Or(notFound).Or(basics).Or(loading)).ToBeVisibleAsync();
    }
}
