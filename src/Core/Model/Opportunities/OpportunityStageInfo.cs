namespace ClearMeasure.Bootcamp.Core.Model.Opportunities;

/// <summary>Stage fields on an opportunity panel.</summary>
public sealed record OpportunityStageInfo(string StageItemKey, string StageLabel, bool IsClosedWon);
