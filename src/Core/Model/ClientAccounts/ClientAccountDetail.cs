namespace ClearMeasure.Bootcamp.Core.Model.ClientAccounts;

/// <summary>Client account page model (S3) without recommendation count tiles.</summary>
public sealed record ClientAccountDetail(
    Guid Id,
    string Name,
    ClientAccountStageInfo Stage,
    ClientAccountCsmInfo Csm);
