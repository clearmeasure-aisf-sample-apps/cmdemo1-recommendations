using Bunit;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;
using ClearMeasure.Bootcamp.UI.Shared.Components;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.UI.Shared.Components;

[TestFixture]
public class RecommendationLibraryViewTests
{
    [Test]
    public void Render_Should_ShowUnavailable_When_FlagOff()
    {
        using var ctx = new BunitContext();
        var component = ctx.Render<RecommendationLibraryView>(p => p
            .Add(x => x.Unavailable, true)
            .Add(x => x.ListStatus, RecommendationLibraryGroupStatus.Loading));

        component.Markup.ShouldContain("unavailable");
    }

    [Test]
    public void Render_Should_ShowEmptyState_When_NoGroups()
    {
        using var ctx = new BunitContext();
        var component = ctx.Render<RecommendationLibraryView>(p => p
            .Add(x => x.Unavailable, false)
            .Add(x => x.CanEdit, true)
            .Add(x => x.Groups, [])
            .Add(x => x.ListStatus, RecommendationLibraryGroupStatus.Empty));

        component.Markup.ShouldContain("No library items yet");
    }

    [Test]
    public void Render_Should_ShowLibraryId_When_GroupHasItem()
    {
        var item = new Recommendation { Id = Guid.NewGuid(), LibraryId = "P1-010", Title = "Row", Pillar = "P1" };
        var groups = new List<PillarGroup> { new("P1", "Pillar 1", [item]) };

        using var ctx = new BunitContext();
        var component = ctx.Render<RecommendationLibraryView>(p => p
            .Add(x => x.Unavailable, false)
            .Add(x => x.CanEdit, false)
            .Add(x => x.Groups, groups)
            .Add(x => x.ListStatus, RecommendationLibraryGroupStatus.Ready));

        component.Markup.ShouldContain("P1-010");
        component.Find($"[data-testid='{RecommendationLibrary.Elements.LibraryRow}{item.Id}']").ShouldNotBeNull();
    }
}
