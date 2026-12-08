using Bunit;
using ClearMeasure.Bootcamp.Core;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using Microsoft.AspNetCore.Components.Authorization;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;

[TestFixture]
public class RecommendationLibraryPageTests
{
    private static readonly Employee LibraryAdmin = EmployeeBuilder.Create("libadmin")
        .WithFirstName("Ada")
        .WithLastName("Admin")
        .WithEmail("ada@example.com")
        .WithProfile(UserProfile.Administrator)
        .Build();
    [Test]
    public async Task Library_OnInitialized_ShouldShowEmptyState_When_NoItems()
    {
        var bus = new StubBusRecommendationLibrary { Recommendations = [] };
        await using var ctx = CreateContext(bus, LibraryAdmin);

        var component = ctx.Render<CascadingAuthenticationState>(p => p.AddChildContent<RecommendationLibrary>());

        await component.WaitForAssertionAsync(() =>
            component.Markup.ShouldContain("No library items yet"));
    }

    [Test]
    public async Task Library_OnInitialized_ShouldGroupItemsByPillar()
    {
        var bus = new StubBusRecommendationLibrary();
        await using var ctx = CreateContext(bus, LibraryAdmin);

        var component = ctx.Render<CascadingAuthenticationState>(p => p.AddChildContent<RecommendationLibrary>());

        await component.WaitForAssertionAsync(() =>
        {
            component.Markup.ShouldContain("P1-001");
            component.Markup.ShouldContain("Be concise");
        });
    }

    [Test]
    public async Task LibraryEdit_OnInitialized_NewItem_ShouldShowEditableForm()
    {
        var bus = new StubBusRecommendationLibrary();
        await using var ctx = CreateContext(bus, LibraryAdmin);

        var component = ctx.Render<CascadingAuthenticationState>(p => p.AddChildContent<RecommendationLibraryEdit>());

        await component.WaitForAssertionAsync(() =>
        {
            component.Find($"[data-testid='{RecommendationLibraryEdit.Elements.LibraryId}']").ShouldNotBeNull();
            component.Markup.ShouldContain("New library item");
        });
    }

    [Test]
    public async Task LibraryEdit_SaveAsync_ShouldSendCreateCommand()
    {
        var bus = new StubBusRecommendationLibrary();
        await using var ctx = CreateContext(bus, LibraryAdmin);

        var component = ctx.Render<CascadingAuthenticationState>(p => p.AddChildContent<RecommendationLibraryEdit>());

        await component.WaitForAssertionAsync(() => component.Find("form").ShouldNotBeNull());

        await component.Find($"[data-testid='{RecommendationLibraryEdit.Elements.LibraryId}']").ChangeAsync(new() { Value = "P1-010" });
        await component.Find($"[data-testid='{RecommendationLibraryEdit.Elements.Title}']").ChangeAsync(new() { Value = $"Save test {Guid.NewGuid():N}" });
        await component.Find($"[data-testid='{RecommendationLibraryEdit.Elements.Save}']").ClickAsync(new());

        await component.WaitForAssertionAsync(() => bus.CreateCommands.Count.ShouldBe(1));
    }

    [Test]
    public async Task LibraryEdit_OnInitialized_ExistingItem_ShouldLoadModel()
    {
        var itemId = Guid.NewGuid();
        var bus = new StubBusRecommendationLibrary
        {
            Recommendations =
            [
                new Recommendation
                {
                    Id = itemId,
                    LibraryId = "P1-002",
                    Pillar = "P1",
                    Title = "Loaded item",
                    Active = true,
                },
            ],
        };
        await using var ctx = CreateContext(bus, LibraryAdmin);

        var component = ctx.Render<CascadingAuthenticationState>(p =>
            p.AddChildContent<RecommendationLibraryEdit>(edit =>
                edit.Add(x => x.ItemId, itemId)));

        await component.WaitForAssertionAsync(() =>
            component.Find($"[data-testid='{RecommendationLibraryEdit.Elements.Title}']").GetAttribute("value")
                .ShouldBe("Loaded item"));
    }

    private static BunitContext CreateContext(StubBusRecommendationLibrary bus, Employee user) =>
        RecommendationLibraryBunitContext.Create(bus, user);
}
