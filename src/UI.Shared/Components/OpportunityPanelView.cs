using ClearMeasure.Bootcamp.Core.Model.Opportunities;
using OpportunityModel = ClearMeasure.Bootcamp.Core.Model.Opportunities.OpportunityDetail;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace ClearMeasure.Bootcamp.UI.Shared.Components;

/// <summary>Opportunity deal panel (S4) without actions.</summary>
public sealed class OpportunityPanelView : ComponentBase
{
    [Parameter] public bool Unavailable { get; set; }
    [Parameter] public bool NotFound { get; set; }
    [Parameter] public OpportunityModel? Detail { get; set; }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        var sequence = 0;
        TeamsPageShellMarkup.Open(builder, ref sequence);
        RenderBody(builder, ref sequence);
        TeamsPageShellMarkup.Close(builder);
    }

    private void RenderBody(RenderTreeBuilder builder, ref int sequence)
    {
        if (Unavailable)
        {
            ContractClientStatusMarkup.Render(
                builder,
                ref sequence,
                OpportunityDetailPage.Elements.Unavailable,
                "Opportunities is unavailable.");
            return;
        }

        if (NotFound)
        {
            ContractClientStatusMarkup.Render(
                builder,
                ref sequence,
                OpportunityDetailPage.Elements.NotFound,
                "Opportunity was not found.");
            return;
        }

        if (Detail is null)
        {
            ContractClientStatusMarkup.Render(builder, ref sequence, null, "Loading...");
            return;
        }

        RenderDetail(builder, ref sequence, Detail);
    }

    private static void RenderDetail(RenderTreeBuilder builder, ref int sequence, OpportunityModel detail)
    {
        RenderHeader(builder, ref sequence, detail);
        RenderBasics(builder, ref sequence, detail);
        RenderEmptyLists(builder, ref sequence);
    }

    private static void RenderHeader(RenderTreeBuilder builder, ref int sequence, OpportunityModel detail)
    {
        builder.OpenElement(sequence++, "header");
        builder.AddAttribute(sequence++, "class", "teams-header");
        builder.OpenElement(sequence++, "h1");
        builder.AddAttribute(sequence++, "data-testid", OpportunityDetailPage.Elements.DealName);
        builder.AddContent(sequence++, detail.Identity.Name);
        builder.CloseElement();
        builder.OpenElement(sequence++, "p");
        builder.AddAttribute(sequence++, "class", "teams-subtitle");
        builder.OpenElement(sequence++, "span");
        builder.AddAttribute(sequence++, "data-testid", OpportunityDetailPage.Elements.StageLabel);
        builder.AddAttribute(sequence++, "data-stage-key", detail.Stage.StageItemKey);
        builder.AddContent(sequence++, detail.Stage.StageLabel);
        builder.CloseElement();
        builder.CloseElement();
        builder.CloseElement();
    }

    private static void RenderBasics(RenderTreeBuilder builder, ref int sequence, OpportunityModel detail)
    {
        builder.OpenElement(sequence++, "section");
        builder.AddAttribute(sequence++, "class", "card mb-4");
        builder.AddAttribute(sequence++, "data-testid", OpportunityDetailPage.Elements.BasicsSection);
        builder.OpenElement(sequence++, "div");
        builder.AddAttribute(sequence++, "class", "card-body");
        builder.AddMarkupContent(sequence++, "<h2 class=\"h5\">Deal</h2>");
        OpportunityDealBasicsMarkup.Render(builder, ref sequence, detail);
        builder.CloseElement();
        builder.CloseElement();
    }

    private static void RenderEmptyLists(RenderTreeBuilder builder, ref int sequence)
    {
        RenderEmptyList(builder, ref sequence, OpportunityDetailPage.Elements.AssessmentsSection, "Assessments");
        RenderEmptyList(builder, ref sequence, OpportunityDetailPage.Elements.RecommendationsSection, "Recommendations from this deal");
        RenderEmptyList(builder, ref sequence, OpportunityDetailPage.Elements.ImplementationSection, "Implementation recommendations");
    }

    private static void RenderEmptyList(RenderTreeBuilder builder, ref int sequence, Enum testId, string title)
    {
        builder.OpenElement(sequence++, "section");
        builder.AddAttribute(sequence++, "class", "card mb-4");
        builder.AddAttribute(sequence++, "data-testid", testId);
        builder.AddMarkupContent(sequence++, $"<div class=\"card-body\"><h2 class=\"h5\">{title}</h2><p>None yet.</p></div>");
        builder.CloseElement();
    }
}