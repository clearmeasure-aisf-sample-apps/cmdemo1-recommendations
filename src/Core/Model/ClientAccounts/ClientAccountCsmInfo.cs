namespace ClearMeasure.Bootcamp.Core.Model.ClientAccounts;

/// <summary>Client success manager fields on a client account detail page.</summary>
public sealed record ClientAccountCsmInfo(Guid? ClientSuccessManagerId, string? ClientSuccessManagerDisplayName);
