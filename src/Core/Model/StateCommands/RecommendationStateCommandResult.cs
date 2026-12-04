// ReSharper disable NotAccessedPositionalProperty.Global -- positional members are the command result returned to callers
// ReSharper disable NotAccessedPositionalProperty.Local -- positional members are the command result returned to callers
// ReSharper disable ClassNeverInstantiated.Global -- result type returned by state-command handlers (wiring lands with DataAccess)
using ClearMeasure.Bootcamp.Core.Services;
namespace ClearMeasure.Bootcamp.Core.Model.StateCommands;

/// <summary>
/// The outcome of executing a <see cref="IRecommendationStateCommand"/>: the mutated recommendation,
/// the present-tense verb used for UI feedback, and an optional debug message.
/// </summary>
public record RecommendationStateCommandResult(
    AssessmentRecommendation Recommendation,
    string TransitionVerbPresentTense = "Save",
    string DebugMessage = "");
