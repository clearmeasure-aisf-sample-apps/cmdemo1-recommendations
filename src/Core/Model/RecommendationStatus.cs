namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>The lifecycle state of a recommendation attached to an assessment.</summary>
public enum RecommendationStatus : byte
{
    /// <summary>The recommendation has been added to the assessment but not yet reviewed.</summary>
    Draft = 0,
    /// <summary>The recommendation is proposed to the client.</summary>
    Recommended = 1,
    /// <summary>The client accepted the recommendation.</summary>
    Accepted = 2,
    /// <summary>The client rejected the recommendation.</summary>
    Rejected = 3
}
