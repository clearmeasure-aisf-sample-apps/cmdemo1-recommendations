namespace ClearMeasure.Bootcamp.Core.Model.Opportunities;

/// <summary>State for the opportunity detail page (S4).</summary>
public sealed record OpportunityDetailPageState(bool Unavailable, bool NotFound, OpportunityDetail? Detail);
