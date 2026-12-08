using System.Globalization;
using ClearMeasure.Bootcamp.Core.Model.Opportunities;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using Microsoft.AspNetCore.Components.Rendering;

namespace ClearMeasure.Bootcamp.UI.Shared.Components;

/// <summary>Deal facts section on the opportunity panel (S4).</summary>
internal static class OpportunityDealBasicsMarkup
{
    internal static void Render(RenderTreeBuilder builder, ref int sequence, OpportunityDetail detail)
    {
        builder.OpenElement(sequence++, "dl");
        builder.AddAttribute(sequence++, "class", "row");
        RenderDefinition(builder, ref sequence, "Account", AccountLinkMarkup(detail));
        RenderDefinition(
            builder,
            ref sequence,
            "Closing date",
            detail.Facts.ClosingDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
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
    }

    private static string AccountLinkMarkup(OpportunityDetail detail) =>
        $"<a href=\"recommendations/clients/{detail.Account.ClientAccountId:D}\" data-testid=\"{OpportunityDetailPage.Elements.AccountLink}\">{detail.Account.ClientAccountName}</a>";

    private static string FormatAmount(decimal? amount) =>
        amount.HasValue ? amount.Value.ToString("C", CultureInfo.InvariantCulture) : "—";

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
}
