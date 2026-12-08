namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>Optional flags on a <see cref="ReferenceListItem"/> row for app logic (spec section 2).</summary>
[Flags]
public enum ReferenceListItemSemantics
{
    /// <summary>No special meaning.</summary>
    // ReSharper disable once UnusedMember.Global -- default flag value for seeded rows without semantics
    None = 0,

    /// <summary>Account stage that counts as a contract client (A40-Client).</summary>
    ContractClientAccountStage = 1,

    /// <summary>Opportunity stage that qualifies as closed-won.</summary>
    ClosedWonOpportunityStage = 2,

    /// <summary>Closed Won (Green) — also closed-won.</summary>
    ClosedWonGreenOpportunityStage = 4,

    /// <summary>Stage used for implementation opportunities the app creates (Proposal/Price Quote).</summary>
    ImplementationOpportunityStage = 8,
}
