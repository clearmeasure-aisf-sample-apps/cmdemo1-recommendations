using MediatR;

namespace ClearMeasure.Bootcamp.Core.Model.StateCommands;

/// <summary>
/// Sets the <see cref="Implementation.Status"/> of an accepted <see cref="AssessmentRecommendation"/>.
/// Valid only when the recommendation is <see cref="RecommendationStatus.Accepted"/>; the handler enforces
/// the guard through <see cref="AssessmentRecommendation.SetImplementationStatus"/>.
/// </summary>
public sealed record SetImplementationStatusCommand(
    AssessmentRecommendation Recommendation,
    ImplementationStatus ImplementationStatus,
    Employee CurrentUser) : IRequest<SetImplementationStatusCommandResult>, IRemotableRequest
{
    /// <summary>
    /// <c>true</c> when the command can execute: the recommendation is accepted. The current user is
    /// recorded but not restricted for this transition.
    /// </summary>
    public bool IsValid()
    {
        _ = CurrentUser;
        return Recommendation.Status.Equals(RecommendationStatus.Accepted);
    }

    /// <summary>
    /// Applies the <see cref="ImplementationStatus"/> to the recommendation. Throws
    /// <see cref="InvalidOperationException"/> when the recommendation is not accepted.
    /// </summary>
    // ReSharper disable once UnusedMember.Global -- in-process and UI paths call Execute; persistence uses the loaded entity in the handler
    public void Execute() => Recommendation.SetImplementationStatus(ImplementationStatus);
}
