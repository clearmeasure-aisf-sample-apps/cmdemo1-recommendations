using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.StateCommands;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Services;

/// <summary>
/// A state-machine command that moves an <see cref="AssessmentRecommendation"/> to the next lifecycle status.
/// Sent through <see cref="IBus"/> (MediatR) and persisted by the recommendation state-command handler.
/// </summary>
public interface IRecommendationStateCommand : IRequest<RecommendationStateCommandResult>
{
    /// <summary>True when the command's begin status, user role, and extra preconditions all hold.</summary>
    bool IsValid();

    /// <summary>Present-tense verb used to match the command by name (for example "Accept").</summary>
    string TransitionVerbPresentTense { get; }

    /// <summary>Workflow role used by the UI to style and order command buttons.</summary>
    // ReSharper disable once UnusedMemberInSuper.Global -- called via interface dispatch by state-machine infrastructure
    CommandRole Role { get; }

    /// <summary>Matches this command against a present-tense command name.</summary>
    // ReSharper disable once UnusedMemberInSuper.Global -- called via interface dispatch by state-machine infrastructure
    bool Matches(string commandName);

    /// <summary>The status the command starts from.</summary>
    // ReSharper disable once UnusedMemberInSuper.Global -- called via interface dispatch by state-machine infrastructure
    RecommendationStatus GetBeginStatus();

    /// <summary>Applies the transition to the recommendation using the supplied context.</summary>
    // ReSharper disable once UnusedMemberInSuper.Global -- called via interface dispatch by state-machine infrastructure
    void Execute(StateCommandContext context);
}
