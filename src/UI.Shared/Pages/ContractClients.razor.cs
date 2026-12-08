using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model.ClientAccounts;
using ClearMeasure.Bootcamp.UI.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace ClearMeasure.Bootcamp.UI.Shared.Pages;

public partial class ContractClients : AppComponentBase
{
    public enum Elements
    {
        Unavailable,
        ClientsTable,
        ClientRow,
        ClientLink,
    }

    [Inject] private IFeatureFlags FeatureFlags { get; set; } = null!;

    private bool _unavailable;
    private ContractClientAccountListItem[]? _items;

    protected override async Task OnInitializedAsync()
    {
        var enabled = await FeatureFlags.IsEnabledAsync(FeatureFlagNames.Assessments);
        var state = await ClientAccountsListSession.LoadAsync(enabled, Bus);
        _unavailable = state.Unavailable;
        _items = state.Items;
    }
}
