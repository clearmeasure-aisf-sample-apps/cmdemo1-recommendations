namespace ClearMeasure.Bootcamp.Core.Model.Opportunities;

/// <summary>Closing date, amount, owners, and description on an opportunity panel.</summary>
public sealed record OpportunityDealFacts(
    DateOnly ClosingDate,
    decimal? Amount,
    OpportunityOwnershipInfo Ownership,
    string? Description);
