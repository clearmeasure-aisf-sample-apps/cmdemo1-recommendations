using Bunit;
using ClearMeasure.Bootcamp.Core;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Services;
using ClearMeasure.Bootcamp.UI.Shared.Authentication;
using ClearMeasure.Bootcamp.UI.Shared.Components.RecommendationLibrary;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using ClearMeasure.Bootcamp.UI.Shared.Services;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using ClearMeasure.Bootcamp.UnitTests.UI.Client.Authentication;
using MediatR;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Palermo.BlazorMvc;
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
    public async Task LibraryComponents_Should_Render_When_GivenTypicalData()
    {
        var bus = new StubBusRecommendationLibrary();
        await using var ctx = CreateContext(bus, LibraryAdmin);
        var item = new Recommendation { Id = Guid.NewGuid(), LibraryId = "P1-099", Title = "Row test", Pillar = "P1", Active = true };
        var group = new RecommendationLibrary.PillarGroup("P1", "Pillar 1", [item]);

        ctx.Render<RecommendationLibraryItemRow>(p => p.Add(x => x.Item, item)).Markup.ShouldContain("P1-099");
        ctx.Render<RecommendationLibraryGroups>(p => p.Add(x => x.Groups, new List<RecommendationLibrary.PillarGroup> { group }))
            .Markup.ShouldContain("P1-099");
        ctx.Render<RecommendationLibraryListShell>(p =>
        {
            p.Add(x => x.CanEdit, true);
            p.Add(x => x.Unavailable, false);
            p.Add(x => x.Groups, new List<RecommendationLibrary.PillarGroup> { group });
        }).Markup.ShouldContain("Row test");
    }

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

    private static BunitContext CreateContext(StubBusRecommendationLibrary bus, Employee user)
    {
        var ctx = new BunitContext();
        ctx.Services.AddSingleton<IBus>(bus);
        ctx.Services.AddSingleton<IUiBus>(new StubUiBus());
        ctx.Services.AddSingleton<IFeatureFlags>(
            new StubFeatureFlags().With(FeatureFlagNames.RecommendationLibrary, true));
        ctx.Services.AddSingleton<IUserSession>(new StubUserSession(user));
        ctx.Services.AddSingleton(TimeProvider.System);
        ctx.JSInterop.Mode = JSRuntimeMode.Loose;

        var bunitAuth = ctx.AddAuthorization();
        bunitAuth.SetAuthorized(user.UserName);
        var customAuth = new CustomAuthenticationStateProvider(new StubUserSessionStore());
        customAuth.Login(user.UserName).GetAwaiter().GetResult();
        ctx.Services.AddSingleton<AuthenticationStateProvider>(customAuth);
        ctx.Services.AddSingleton(customAuth);

        return ctx;
    }
}

/// <summary>Stub bus for recommendation library Blazor tests.</summary>
internal sealed class StubBusRecommendationLibrary : StubBus
{
    public List<CreateRecommendationCommand> CreateCommands { get; } = [];

    public Recommendation[] Recommendations { get; init; } =
    [
        new()
        {
            Id = Guid.NewGuid(),
            LibraryId = "P1-001",
            Pillar = "P1",
            Title = "Be concise",
            Active = true,
        },
    ];

    public override Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
    {
        switch (request)
        {
            case ReferenceListQuery { ListKey: ReferenceListKeys.Pillar }:
                return Task.FromResult<TResponse>((TResponse)(object)new[]
                {
                    new ReferenceListItem { ListKey = ReferenceListKeys.Pillar, ItemKey = "P1", DisplayLabel = "Pillar 1", SortOrder = 1 },
                });
            case ReferenceListQuery { ListKey: ReferenceListKeys.Priority }:
                return Task.FromResult<TResponse>((TResponse)(object)new[]
                {
                    new ReferenceListItem { ListKey = ReferenceListKeys.Priority, ItemKey = "High", DisplayLabel = "High", SortOrder = 1 },
                });
            case RecommendationsQuery:
                return Task.FromResult<TResponse>((TResponse)(object)Recommendations);
            case CreateRecommendationCommand create:
                CreateCommands.Add(create);
                return Task.FromResult<TResponse>(
                    (TResponse)(object)RecommendationResult.Success(Guid.NewGuid(), "created"));
            case UpdateRecommendationCommand update:
                return Task.FromResult<TResponse>(
                    (TResponse)(object)RecommendationResult.Success(update.Id, "updated"));
        }

        return base.Send(request);
    }
}
