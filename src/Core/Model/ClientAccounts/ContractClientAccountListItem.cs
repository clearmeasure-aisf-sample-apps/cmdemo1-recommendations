namespace ClearMeasure.Bootcamp.Core.Model.ClientAccounts;

/// <summary>One row on the contract clients list (S2).</summary>
public sealed record ContractClientAccountListItem(
    Guid Id,
    string Name,
    string AccountStageLabel,
    string? ClientSuccessManagerDisplayName);
