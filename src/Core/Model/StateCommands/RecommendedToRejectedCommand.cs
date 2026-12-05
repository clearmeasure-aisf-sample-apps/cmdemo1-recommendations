using ClearMeasure.Bootcamp.Core.Services;

// ReSharper disable MemberAccessedViaBase.Global -- record implements IRecommendationStateCommand for bus dispatch
namespace ClearMeasure.Bootcamp.Core.Model.StateCommands;

/// <summary>
/// Moves a recommendation from Recommended to Rejected, declining it. Any employee may reject
/// (rejection is a decision, not a creation act).
/// </summary>
public record RecommendedToRejectedCommand(AssessmentRecommendation Recommendation, Employee CurrentUser)
    : RecommendationStateCommandBase(Recommendation, CurrentUser)
{
    /// <inheritdoc />
    public override string Name => "Reject";

    /// <inheritdoc />
    public override CommandRole Role => CommandRole.Destructive;

    /// <inheritdoc />
    public override RecommendationStatus GetBeginStatus() => RecommendationStatus.Recommended;

    /// <inheritdoc />
    public override void Execute(StateCommandContext context)
    {
        Recommendation.ChangeStatus(RecommendationStatus.Rejected);
        Recommendation.RecordProgress(context.CurrentDateTime);
    }
}
