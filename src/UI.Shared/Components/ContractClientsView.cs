using ClearMeasure.Bootcamp.Core.Model.ClientAccounts;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace ClearMeasure.Bootcamp.UI.Shared.Components;

/// <summary>Renders the contract clients list (S2).</summary>
public sealed class ContractClientsView : ComponentBase
{
    [Parameter] public bool Unavailable { get; set; }
    [Parameter] public ContractClientAccountListItem[]? Items { get; set; }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        var sequence = 0;
        TeamsPageShellMarkup.Open(builder, ref sequence);
        RenderHeader(builder, ref sequence);
        RenderBody(builder, ref sequence);
        TeamsPageShellMarkup.Close(builder);
    }

    private static void RenderHeader(RenderTreeBuilder builder, ref int sequence)
    {
        builder.OpenElement(sequence++, "header");
        builder.AddAttribute(sequence++, "class", "teams-header");
        builder.AddMarkupContent(sequence++, "<h1>Clients</h1><p class=\"teams-subtitle\">Contract clients (A40-Client).</p>");
        builder.CloseElement();
    }

    private void RenderBody(RenderTreeBuilder builder, ref int sequence)
    {
        if (Unavailable)
        {
            ContractClientStatusMarkup.Render(builder, ref sequence, ContractClients.Elements.Unavailable, "Clients is unavailable.");
            return;
        }

        if (Items is null)
        {
            ContractClientStatusMarkup.Render(builder, ref sequence, null, "Loading...");
            return;
        }

        RenderTable(builder, ref sequence, Items);
    }

    private static void RenderTable(RenderTreeBuilder builder, ref int sequence, ContractClientAccountListItem[] items)
    {
        builder.OpenElement(sequence++, "table");
        builder.AddAttribute(sequence++, "class", "table table-hover");
        builder.AddAttribute(sequence++, "data-testid", ContractClients.Elements.ClientsTable);
        builder.AddMarkupContent(
            sequence++,
            "<thead><tr><th>Account</th><th>Stage</th><th>Client Success Manager</th></tr></thead>");
        builder.OpenElement(sequence++, "tbody");
        foreach (var item in items)
        {
            RenderRow(builder, ref sequence, item);
        }

        builder.CloseElement();
        builder.CloseElement();
    }

    private static void RenderRow(RenderTreeBuilder builder, ref int sequence, ContractClientAccountListItem item)
    {
        builder.OpenElement(sequence++, "tr");
        builder.AddAttribute(sequence++, "data-testid", ContractClients.Elements.ClientRow);
        builder.OpenElement(sequence++, "td");
        builder.OpenElement(sequence++, "a");
        builder.AddAttribute(sequence++, "href", $"recommendations/clients/{item.Id:D}");
        builder.AddAttribute(sequence++, "data-testid", ContractClients.Elements.ClientLink);
        builder.AddContent(sequence++, item.Name);
        builder.CloseElement();
        builder.CloseElement();
        builder.OpenElement(sequence++, "td");
        builder.AddContent(sequence++, item.AccountStageLabel);
        builder.CloseElement();
        builder.OpenElement(sequence++, "td");
        builder.AddContent(sequence++, item.ClientSuccessManagerDisplayName ?? "—");
        builder.CloseElement();
        builder.CloseElement();
    }
}
