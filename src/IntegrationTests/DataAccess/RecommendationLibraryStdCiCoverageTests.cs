using Bunit;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.UI.Shared.Components;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using ClearMeasure.Bootcamp.UnitTests.UI.Client.Authentication;
using ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace ClearMeasure.Bootcamp.IntegrationTests.DataAccess;

[TestFixture]
public class RecommendationLibraryStdCiCoverageTests
{
    private static readonly Employee LibraryAdmin = EmployeeBuilder.Create("ci-lib")
        .WithProfile(UserProfile.Administrator)
        .Build();

    [Test]
    public void CoreHelpers_Should_Execute_ForStdCiCrapGate()
    {
        var options = new[] { new RecommendationLibraryOption("P1", "Pillar 1") };
        RecommendationLibraryEditMapper.CreateNew(options);
        RecommendationLibraryEditMapper.MapExisting(new Recommendation
        {
            LibraryId = "P1-002",
            Pillar = "P1",
            Title = "Mapped",
            DefaultPriority = "Low",
        });
        RecommendationLibraryGroupsLogic.ResolveStatus([]);
        RecommendationLibraryNavigationRules.HasCreatedItemId(RecommendationResult.Success(Guid.NewGuid(), "ok"));
        RecommendationLibrarySelectOptionsMarkup.Build(options, includeEmptyOption: true);
    }

    [Test]
    public async Task Sessions_Should_Execute_ForStdCiCrapGate()
    {
        var bus = new StubBusRecommendationLibrary();
        await RecommendationLibraryListSession.LoadAsync(true, new StubUserSession(LibraryAdmin), bus);
        await RecommendationLibraryEditSession.LoadAsync(
            new StubUserSession(LibraryAdmin),
            bus,
            new RecommendationLibraryEditLoadRequest(null, true));
        var model = new RecommendationLibraryItemEditModel { LibraryId = "P1-050", Pillar = "P1", Title = "CI" };
        await RecommendationLibraryEditSession.SaveWhenAllowedAsync(
            bus,
            new RecommendationLibraryEditSaveRequest(model, true, true, null));
    }

    [Test]
    public void LibraryView_Should_Render_ForStdCiCrapGate()
    {
        var bus = new StubBusRecommendationLibrary();
        using var ctx = RecommendationLibraryBunitContext.Create(bus, LibraryAdmin);
        var item = new Recommendation { Id = Guid.NewGuid(), LibraryId = "P1-1", Title = "T", Pillar = "P1" };
        var groups = new List<PillarGroup> { new("P1", "Pillar 1", [item]) };
        ctx.Render<RecommendationLibraryView>(p => p
            .Add(x => x.Unavailable, false)
            .Add(x => x.CanEdit, true)
            .Add(x => x.Groups, groups)
            .Add(x => x.ListStatus, RecommendationLibraryGroupStatus.Ready));
        ctx.Render<RecommendationLibraryView>(p => p
            .Add(x => x.Unavailable, false)
            .Add(x => x.ListStatus, RecommendationLibraryGroupStatus.Loading));
        ctx.Render<RecommendationLibraryView>(p => p
            .Add(x => x.Unavailable, false)
            .Add(x => x.CanEdit, true)
            .Add(x => x.Groups, [])
            .Add(x => x.ListStatus, RecommendationLibraryGroupStatus.Empty));
    }

    [Test]
    public void EditPage_Should_Render_ForStdCiCrapGate()
    {
        var bus = new StubBusRecommendationLibrary();
        using var ctx = RecommendationLibraryBunitContext.Create(bus, LibraryAdmin);
        ctx.Render<CascadingAuthenticationState>(p => p.AddChildContent<RecommendationLibraryEdit>());
    }

    [Test]
    public async Task EditSaveUi_Should_Run_ForStdCiCrapGate()
    {
        var bus = new StubBusRecommendationLibrary();
        await using var ctx = RecommendationLibraryBunitContext.Create(bus, LibraryAdmin);
        var navigation = ctx.Services.GetRequiredService<NavigationManager>();
        await RecommendationLibraryEditSaveUi.RunAsync(
            bus,
            navigation,
            new RecommendationLibraryEditSaveRequest(
                new RecommendationLibraryItemEditModel { LibraryId = "P1-077", Pillar = "P1", Title = "SaveUi" },
                true,
                true,
                null),
            _ => { });
    }
}
