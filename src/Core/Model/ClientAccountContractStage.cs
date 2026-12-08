namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>Account stage rules for contract clients (spec feature 4).</summary>
public static class ClientAccountContractStage
{
    /// <summary>Item key for A40-Client in <see cref="ReferenceListKeys.AccountStage"/>.</summary>
    public const string ContractClientItemKey = "A40";

    /// <summary>Returns whether the stage item key is flagged as a contract client in reference data.</summary>
    public static bool IsContractClient(string itemKey, ReferenceListItemSemantics semantics) =>
        !string.IsNullOrEmpty(itemKey)
        && (semantics & ReferenceListItemSemantics.ContractClientAccountStage) != 0;
}
