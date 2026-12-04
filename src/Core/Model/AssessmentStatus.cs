namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>The lifecycle state of an assessment.</summary>
public enum AssessmentStatus
{
    /// <summary>The assessment has been drafted but not yet submitted.</summary>
    Draft,
    /// <summary>The assessment is active and being worked on.</summary>
    Active,
    /// <summary>The assessment is complete and closed.</summary>
    Closed
}
