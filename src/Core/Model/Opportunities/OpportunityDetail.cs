namespace ClearMeasure.Bootcamp.Core.Model.Opportunities;

/// <summary>Opportunity panel model (S4) without actions.</summary>
public sealed record OpportunityDetail(
    OpportunityIdentity Identity,
    OpportunityStageInfo Stage,
    OpportunityAccountLink Account,
    OpportunityDealFacts Facts);
