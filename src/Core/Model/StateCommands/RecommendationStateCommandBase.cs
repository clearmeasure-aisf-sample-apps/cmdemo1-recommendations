using ClearMeasure.Bootcamp.Core.Services;

// ReSharper disable MemberCanBeProtected.Global, MemberCanBePrivate.Global -- Name/Role are abstract API overridden by derived records and exposed to UI
// ReSharper disable UnusedParameter.Global -- context is part of the IRecommendationStateCommand.Execute contract
// ReSharper disable MemberAccessedViaBase.Global -- record implements IRecommendationStateCommand for bus dispatch
namespace ClearMeasure.Bootcamp.Core.Model.StateCommands;

/// <summary>
/// Shared behavior for recommendation lifecycle state commands: a command is valid when the
/// recommendation is in its begin status and the current user may execute it. Derived records supply
/// the verb, role, begin status, and the transition itself.
/// </summary>
public abstract record RecommendationStateCommandBase(AssessmentRecommendation Recommendation, Employee CurrentUser)
    : IRecommendationStateCommand
{
    /// <summary>Present-tense verb identifying the transition (for example "Accept").</summary>
    public abstract string Name { get; }

    /// <inheritdoc />
    public string TransitionVerbPresentTense => Name;

    /// <inheritdoc />
    public abstract CommandRole Role { get; }

    /// <inheritdoc />
    public bool IsValid()
    {
        return Recommendation.Status.Equals(GetBeginStatus()) && UserCanExecute(CurrentUser);
    }

    /// <inheritdoc />
    public bool Matches(string commandName)
    {
        return TransitionVerbPresentTense == commandName;
    }

    /// <inheritdoc />
    public abstract RecommendationStatus GetBeginStatus();

    /// <inheritdoc />
    public abstract void Execute(StateCommandContext context);

    /// <summary>
    /// Role precondition beyond the begin status. Defaults to true (any employee may decide);
    /// creation-act commands override it to require the creator.
    /// </summary>
    protected virtual bool UserCanExecute(Employee currentUser) => true;
}
