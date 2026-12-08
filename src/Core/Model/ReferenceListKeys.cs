namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>Stable list identifiers for <see cref="ReferenceListItem"/> rows (spec feature 2).</summary>
public static class ReferenceListKeys
{
    /// <summary>Pillar 1–5 placeholder labels (Administrator may rename display text).</summary>
    public const string Pillar = "Pillar";

    /// <summary>Recommendation priority: High, Medium, Low.</summary>
    public const string Priority = "Priority";

    /// <summary>Client recommendation lifecycle stage (eight values).</summary>
    public const string RecommendationStage = "RecommendationStage";

    /// <summary>Assessment process status.</summary>
    public const string AssessmentStatus = "AssessmentStatus";

    /// <summary>Assessment type: Initial, Reassessment, Other.</summary>
    public const string AssessmentType = "AssessmentType";

    /// <summary>Who implements an accepted recommendation.</summary>
    public const string ImplementationOwner = "ImplementationOwner";

    /// <summary>Account-level health from the daily job.</summary>
    public const string RecommendationHealth = "RecommendationHealth";

    /// <summary>CRM account stage choices.</summary>
    public const string AccountStage = "AccountStage";

    /// <summary>CRM opportunity (deal) stage choices.</summary>
    public const string OpportunityStage = "OpportunityStage";
}
