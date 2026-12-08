using ClearMeasure.Bootcamp.Core.Model.ClientAccounts;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using Microsoft.AspNetCore.Components.Rendering;

namespace ClearMeasure.Bootcamp.UI.Shared.Components;

/// <summary>Header block for a client account detail page.</summary>
internal static class ContractClientDetailHeaderMarkup
{
    internal static void Render(RenderTreeBuilder builder, ref int sequence, ClientAccountDetail detail)
    {
        builder.OpenElement(sequence++, "header");
        builder.AddAttribute(sequence++, "class", "teams-header");
        builder.OpenElement(sequence++, "h1");
        builder.AddAttribute(sequence++, "data-testid", ContractClientDetail.Elements.AccountName);
        builder.AddContent(sequence++, detail.Name);
        builder.CloseElement();
        builder.AddMarkupContent(
            sequence++,
            $"<p class=\"teams-subtitle\"><span data-testid=\"{ContractClientDetail.Elements.AccountStage}\" data-stage-key=\"{detail.Stage.AccountStageItemKey}\">{detail.Stage.AccountStageLabel}</span></p>");
        builder.CloseElement();
    }
}
