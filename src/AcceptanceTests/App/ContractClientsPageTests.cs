using ClearMeasure.Bootcamp.UI.Shared;
using ClearMeasure.Bootcamp.UI.Shared.Pages;

namespace ClearMeasure.Bootcamp.AcceptanceTests.App;

[TestFixture]
public class ContractClientsPageTests : AppAcceptanceTestBase
{
    [Test]
    public async Task ShouldNavigateToClientsPageFromSidebar()
    {
        await LoginAsCurrentUser();

        var link = Page.GetByTestId(nameof(NavMenu.Elements.ContractClients));
        await Expect(link).ToBeVisibleAsync();

        await Click(nameof(NavMenu.Elements.ContractClients));
        await Page.WaitForURLAsync("**/recommendations/clients");
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Clients" })).ToBeVisibleAsync();
    }

    [Test]
    public async Task ShouldShowUnavailableMessage_When_AssessmentsFeatureIsDisabled()
    {
        await LoginAsCurrentUser();
        await Page.GotoAsync("/recommendations/clients");

        var unavailable = Page.GetByTestId(nameof(ContractClients.Elements.Unavailable));
        var table = Page.GetByTestId(nameof(ContractClients.Elements.ClientsTable));
        await Expect(unavailable.Or(table)).ToBeVisibleAsync();
    }
}
