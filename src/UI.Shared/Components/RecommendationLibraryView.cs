using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace ClearMeasure.Bootcamp.UI.Shared.Components;

/// <summary>Renders the recommendation library list without nested Razor control flow.</summary>
public sealed class RecommendationLibraryView : ComponentBase
{
    [Parameter] public bool Unavailable { get; set; }
    [Parameter] public bool CanEdit { get; set; }
    [Parameter] public List<PillarGroup>? Groups { get; set; }
    [Parameter] public RecommendationLibraryGroupStatus ListStatus { get; set; }

    protected override void BuildRenderTree(RenderTreeBuilder builder) =>
        RecommendationLibraryListMarkup.Render(builder, Unavailable, CanEdit, Groups, ListStatus);
}

/// <summary>Render-tree helpers for <see cref="RecommendationLibraryView"/>.</summary>
internal static class RecommendationLibraryListMarkup
{
    internal static void Render(
        RenderTreeBuilder builder,
        bool unavailable,
        bool canEdit,
        List<PillarGroup>? groups,
        RecommendationLibraryGroupStatus listStatus)
    {
        OpenPageShell(builder);
        RenderHeader(builder, canEdit);
        RenderBody(builder, unavailable, groups, listStatus);
        ClosePageShell(builder);
    }

    private static void RenderHeader(RenderTreeBuilder builder, bool canEdit)
    {
        builder.OpenElement(0, "header");
        builder.AddAttribute(1, "class", "teams-header");
        builder.AddMarkupContent(2, "<h1>Recommendation Library</h1><p class=\"teams-subtitle\">Standard recommendations grouped by pillar.</p>");
        if (canEdit)
        {
            builder.AddMarkupContent(
                3,
                $"<a class=\"btn btn-primary\" data-testid=\"{RecommendationLibrary.Elements.NewLibraryItem}\" href=\"recommendations/library/new\">New library item</a>");
        }

        builder.CloseElement();
    }

    private static void RenderBody(
        RenderTreeBuilder builder,
        bool unavailable,
        List<PillarGroup>? groups,
        RecommendationLibraryGroupStatus listStatus)
    {
        if (unavailable)
        {
            RenderUnavailable(builder);
            return;
        }

        RenderListBody(builder, groups, listStatus);
    }

    private static void RenderListBody(
        RenderTreeBuilder builder,
        List<PillarGroup>? groups,
        RecommendationLibraryGroupStatus listStatus)
    {
        switch (listStatus)
        {
            case RecommendationLibraryGroupStatus.Loading:
                RenderLoading(builder);
                break;
            case RecommendationLibraryGroupStatus.Empty:
                RenderEmpty(builder);
                break;
            default:
                RenderGroups(builder, groups!);
                break;
        }
    }

    private static void RenderUnavailable(RenderTreeBuilder builder) =>
        builder.AddMarkupContent(
            0,
            $"<div class=\"teams-unavailable\" role=\"status\" data-testid=\"{RecommendationLibrary.Elements.Unavailable}\">Recommendation Library is unavailable.</div>");

    private static void RenderLoading(RenderTreeBuilder builder) =>
        builder.AddMarkupContent(0, "<div class=\"teams-loading\" role=\"status\"><p>Loading...</p></div>");

    private static void RenderEmpty(RenderTreeBuilder builder) =>
        builder.AddMarkupContent(
            0,
            $"<div class=\"teams-empty-state\" role=\"status\" data-testid=\"{RecommendationLibrary.Elements.EmptyState}\">No library items yet.</div>");

    private static void RenderGroups(RenderTreeBuilder builder, List<PillarGroup> groups)
    {
        foreach (var group in groups)
        {
            RenderGroup(builder, group);
        }
    }

    private static void RenderGroup(RenderTreeBuilder builder, PillarGroup group)
    {
        builder.OpenElement(0, "section");
        builder.AddAttribute(1, "class", "building-card");
        builder.AddAttribute(2, "data-testid", $"{RecommendationLibrary.Elements.PillarGroup}{group.PillarKey}");
        builder.AddMarkupContent(3, $"<h2>{group.PillarLabel}</h2>");
        builder.AddMarkupContent(4, "<table class=\"table\"><thead><tr><th>Library ID</th><th>Name</th><th>Priority</th><th>Active</th></tr></thead><tbody>");
        foreach (var item in group.Items)
        {
            RenderRow(builder, item);
        }

        builder.AddMarkupContent(5, "</tbody></table>");
        builder.CloseElement();
    }

    private static void RenderRow(RenderTreeBuilder builder, Recommendation item)
    {
        var priority = string.IsNullOrWhiteSpace(item.DefaultPriority) ? "—" : item.DefaultPriority;
        var active = item.Active ? "Yes" : "Inactive";
        builder.AddMarkupContent(
            0,
            $"<tr data-testid=\"{RecommendationLibrary.Elements.LibraryRow}{item.Id}\"><td><a href=\"recommendations/library/{item.Id}\">{item.LibraryId}</a></td><td>{item.Title}</td><td>{priority}</td><td>{active}</td></tr>");
    }

    private static void OpenPageShell(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, "div");
        builder.AddAttribute(1, "class", "teams-page");
        builder.OpenElement(2, "div");
        builder.AddAttribute(3, "class", "teams-container");
    }

    private static void ClosePageShell(RenderTreeBuilder builder)
    {
        builder.CloseElement();
        builder.CloseElement();
    }
}
