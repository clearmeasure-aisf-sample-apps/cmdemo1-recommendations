using ClearMeasure.Bootcamp.Core.Model;

namespace ClearMeasure.Bootcamp.Core.Model.StateCommands;

/// <summary>
/// Result of a <see cref="SetImplementationStatusCommand"/>: the updated recommendation and the
/// implementation status that was applied.
/// </summary>
public sealed record SetImplementationStatusCommandResult(
    AssessmentRecommendation Recommendation,
    ImplementationStatus ImplementationStatus);
