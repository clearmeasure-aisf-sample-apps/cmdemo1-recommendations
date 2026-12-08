using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.ClientAccounts;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace ClearMeasure.Bootcamp.UI.Shared.Components;

/// <summary>Renders a client account detail page (S3).</summary>
public sealed class ContractClientDetailView : ComponentBase
{
    [Parameter] public bool Unavailable { get; set; }
    [Parameter] public bool NotFound { get; set; }
    [Parameter] public ClientAccountDetailBody? Body { get; set; }
    [Parameter] public Employee[]? ManagerOptions { get; set; }
    [Parameter] public Guid? SelectedManagerId { get; set; }
    [Parameter] public EventCallback<Guid?> SelectedManagerIdChanged { get; set; }
    [Parameter] public string? SaveMessage { get; set; }
    [Parameter] public EventCallback SaveClientSuccessManager { get; set; }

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
            ContractClientStatusMarkup.Render(builder, ref sequence, ContractClientDetail.Elements.Unavailable, "Clients is unavailable.");
            return;
        }

        if (NotFound)
        {
            ContractClientStatusMarkup.Render(builder, ref sequence, ContractClientDetail.Elements.NotFound, "Client account was not found.");
            return;
        }

        if (Body is null)
        {
            ContractClientStatusMarkup.Render(builder, ref sequence, null, "Loading...");
            return;
        }

        var bindings = new ContractClientCsmBindings(SelectedManagerId, SelectedManagerIdChanged, SaveClientSuccessManager, this);
        var csm = new ContractClientDetailSectionsMarkup.CsmUiState(ManagerOptions, bindings, SaveMessage);
        var model = new ContractClientDetailSectionsMarkup.Model(this, Body, csm);
        ContractClientDetailSectionsMarkup.Render(builder, ref sequence, model);
    }
}