using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.StateCommands;
using MediatR;

// ReSharper disable MemberAccessedViaBase.Global -- interface members are dispatched through implementations by the bus/handlers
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
    CommandRole Role { get; }

    /// <summary>Matches this command against a present-tense command name.</summary>
    bool Matches(string commandName);

    /// <summary>The status the command starts from.</summary>
    RecommendationStatus GetBeginStatus();

    /// <summary>Applies the transition to the recommendation using the supplied context.</summary>
    void Execute(StateCommandContext context);
}
