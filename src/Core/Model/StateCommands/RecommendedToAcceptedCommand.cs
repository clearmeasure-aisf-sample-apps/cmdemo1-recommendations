using ClearMeasure.Bootcamp.Core.Services;

// ReSharper disable MemberAccessedViaBase.Global -- record implements IRecommendationStateCommand for bus dispatch
namespace ClearMeasure.Bootcamp.Core.Model.StateCommands;

/// <summary>
/// Moves a recommendation from Recommended to Accepted, starting an implementation in the
/// Not Started state. Any employee may accept (acceptance is a decision, not a creation act).
/// </summary>
public record RecommendedToAcceptedCommand(AssessmentRecommendation Recommendation, Employee CurrentUser)
    : RecommendationStateCommandBase(Recommendation, CurrentUser)
{
    /// <inheritdoc />
    public override string Name => "Accept";

    /// <inheritdoc />
    public override CommandRole Role => CommandRole.Forward;

    /// <inheritdoc />
    public override RecommendationStatus GetBeginStatus() => RecommendationStatus.Recommended;

    /// <inheritdoc />
    public override void Execute(StateCommandContext context)
    {
        Recommendation.StartImplementation();
        Recommendation.ChangeStatus(RecommendationStatus.Accepted);
        Recommendation.RecordProgress(context.CurrentDateTime);
    }
}
