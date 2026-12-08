namespace ClearMeasure.Bootcamp.Core.Model.Opportunities;

/// <summary>State for <see cref="UI.Shared.Pages.OpportunityDetailPage"/>.</summary>
public sealed record OpportunityDetailPageState(bool Unavailable, bool NotFound, OpportunityDetail? Detail);