namespace ClearMeasure.Bootcamp.Core.Model.Opportunities;

/// <summary>Account link fields on an opportunity panel.</summary>
public sealed record OpportunityAccountLink(Guid ClientAccountId, string ClientAccountName);
