namespace ClearMeasure.Bootcamp.Core.Model.ClientAccounts;

/// <summary>State for <see cref="ClearMeasure.Bootcamp.UI.Shared.Pages.ContractClients"/>.</summary>
public sealed record ClientAccountsListPageState(bool Unavailable, ContractClientAccountListItem[]? Items);