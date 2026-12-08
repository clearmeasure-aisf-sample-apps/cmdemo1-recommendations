namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>Closed-won rules for opportunity stages (spec feature 5).</summary>
public static class OpportunityStageRules
{
    /// <summary>Returns true when reference semantics mark the stage as closed-won (including Green).</summary>
    public static bool IsClosedWonStage(ReferenceListItemSemantics semantics) =>
        (semantics & ReferenceListItemSemantics.ClosedWonOpportunityStage) != 0;
}
