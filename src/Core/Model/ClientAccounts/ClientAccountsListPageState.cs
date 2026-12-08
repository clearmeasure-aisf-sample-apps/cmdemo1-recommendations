namespace ClearMeasure.Bootcamp.Core.Model.ClientAccounts;

/// <summary>State for the contract clients list page (S2).</summary>
public sealed record ClientAccountsListPageState(bool Unavailable, ContractClientAccountListItem[]? Items);
