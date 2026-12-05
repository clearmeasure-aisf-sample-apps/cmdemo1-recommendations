// ReSharper disable NotAccessedPositionalProperty.Global -- positional members are the command result returned to callers
// ReSharper disable NotAccessedPositionalProperty.Local -- positional members are the command result returned to callers
// ReSharper disable ClassNeverInstantiated.Global -- result type returned by MediatR handlers
namespace ClearMeasure.Bootcamp.Core.Model.StateCommands;

/// <summary>
/// Result of a <see cref="SetImplementationStatusCommand"/>: the updated recommendation and the
/// implementation status that was applied.
/// </summary>
public sealed record SetImplementationStatusCommandResult(
    AssessmentRecommendation Recommendation,
    ImplementationStatus ImplementationStatus);
