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
            RenderMessage(builder, ref sequence, OpportunityDetailPage.Elements.Unavailable, "Opportunities is unavailable.");
            return;
        }

        if (NotFound)
        {
            RenderMessage(builder, ref sequence, OpportunityDetailPage.Elements.NotFound, "Opportunity was not found.");
            return;
        }

        if (Detail is null)
        {
            RenderMessage(builder, ref sequence, null, "Loading...");
            return;
        }

        RenderDetail(builder, ref sequence, Detail);
    }

    private static void RenderMessage(RenderTreeBuilder builder, ref int sequence, Enum? testId, string message)
    {
        builder.OpenElement(sequence++, "div");
        builder.AddAttribute(sequence++, "class", "teams-unavailable");
        builder.AddAttribute(sequence++, "role", "status");
        if (testId is not null)
        {
            builder.AddAttribute(sequence++, "data-testid", testId);
        }

        builder.OpenElement(sequence++, "p");
        builder.AddContent(sequence++, message);
        builder.CloseElement();
        builder.CloseElement();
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
        builder.OpenElement(sequence++, "dl");
        builder.AddAttribute(sequence++, "class", "row");
        RenderDefinition(builder, ref sequence, "Account", AccountLinkMarkup(detail));
        RenderDefinition(builder, ref sequence, "Closing date", detail.Facts.ClosingDate.ToString("yyyy-MM-dd"));
        RenderDefinition(builder, ref sequence, "Amount", FormatAmount(detail.Facts.Amount));
        RenderDefinition(builder, ref sequence, "Owner", detail.Facts.Ownership.OwnerDisplayName);
        RenderDefinition(
            builder,
            ref sequence,
            "Assigned CM project owner",
            detail.Facts.Ownership.AssignedCmProjectOwnerDisplayName ?? "—");
        RenderDefinition(builder, ref sequence, "Closed won", detail.Stage.IsClosedWon ? "Yes" : "No");
        if (!string.IsNullOrWhiteSpace(detail.Facts.Description))
        {
            RenderDefinition(builder, ref sequence, "Description", detail.Facts.Description);
        }

        builder.CloseElement();
        builder.CloseElement();
        builder.CloseElement();
    }

    private static string AccountLinkMarkup(OpportunityModel detail) =>
        $"<a href=\"recommendations/clients/{detail.Account.ClientAccountId:D}\" data-testid=\"{OpportunityDetailPage.Elements.AccountLink}\">{detail.Account.ClientAccountName}</a>";

    private static string FormatAmount(decimal? amount) => amount.HasValue ? amount.Value.ToString("C") : "—";

    private static void RenderDefinition(RenderTreeBuilder builder, ref int sequence, string term, string valueHtml)
    {
        builder.OpenElement(sequence++, "dt");
        builder.AddAttribute(sequence++, "class", "col-sm-4");
        builder.AddContent(sequence++, term);
        builder.CloseElement();
        builder.OpenElement(sequence++, "dd");
        builder.AddAttribute(sequence++, "class", "col-sm-8");
        builder.AddMarkupContent(sequence++, valueHtml);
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