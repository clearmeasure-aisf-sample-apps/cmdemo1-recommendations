using ClearMeasure.Bootcamp.Core.Services;

// ReSharper disable MemberAccessedViaBase.Global -- record implements IRecommendationStateCommand for bus dispatch
namespace ClearMeasure.Bootcamp.Core.Model.StateCommands;

/// <summary>
/// Moves a recommendation from Draft to Recommended, putting it forward for a decision.
/// Only the creator may recommend their own draft.
/// </summary>
public record DraftToRecommendedCommand(AssessmentRecommendation Recommendation, Employee CurrentUser)
    : RecommendationStateCommandBase(Recommendation, CurrentUser)
{
    /// <inheritdoc />
    public override string Name => "Recommend";

    /// <inheritdoc />
    public override CommandRole Role => CommandRole.Forward;

    /// <inheritdoc />
    public override RecommendationStatus GetBeginStatus() => RecommendationStatus.Draft;

    /// <inheritdoc />
    public override void Execute(StateCommandContext context)
    {
        Recommendation.ChangeStatus(RecommendationStatus.Recommended);
        Recommendation.RecordProgress(context.CurrentDateTime);
    }

    /// <inheritdoc />
    protected override bool UserCanExecute(Employee currentUser)
    {
        return Recommendation.Creator is not null && currentUser.Equals(Recommendation.Creator);
    }
}
