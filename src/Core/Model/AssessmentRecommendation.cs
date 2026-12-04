using ClearMeasure.Bootcamp.Core.Model.StateCommands;
using ClearMeasure.Bootcamp.Core.Services;

// ReSharper disable UnusedMember.Global -- lifecycle model surface consumed by UI, DataAccess, and state commands (wiring expands in follow-up PRs)
// ReSharper disable AutoPropertyCanBeMadeGetOnly.Global -- setters required for lifecycle transitions and forthcoming persistence
namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>
/// A recommendation attached to an assessment, derived from a library <see cref="Recommendation"/>. The
/// pillar, title and body are copied at creation time; later edits to the library item do not change it.
/// Its lifecycle is Draft → Recommended → Accepted | Rejected; accepting starts an
/// <see cref="Implementation"/> in the Not Started state.
/// </summary>
public class AssessmentRecommendation : EntityBase<AssessmentRecommendation>
{
    /// <summary>Maximum length of <see cref="Pillar"/>, matching <see cref="Recommendation.PillarMaxLength"/>.</summary>
    public const int PillarMaxLength = Recommendation.PillarMaxLength;

    /// <summary>Maximum length of <see cref="Title"/>, matching <see cref="Recommendation.TitleMaxLength"/>.</summary>
    public const int TitleMaxLength = Recommendation.TitleMaxLength;

    /// <summary>Maximum length of <see cref="Body"/>, matching <see cref="Recommendation.BodyMaxLength"/>.</summary>
    public const int BodyMaxLength = Recommendation.BodyMaxLength;

    /// <summary>Creates an empty assessment recommendation. Used by EF Core and serialization.</summary>
    public AssessmentRecommendation()
    {
        Pillar = null!;
        Title = null!;
    }

    /// <summary>Unique identifier of the assessment recommendation.</summary>
    public override Guid Id { get; set; }

    /// <summary>The pillar copied from the library recommendation.</summary>
    public string Pillar { get; init; }

    /// <summary>The title copied from the library recommendation.</summary>
    public string Title { get; init; }

    /// <summary>The body copied from the library recommendation, if it had one.</summary>
    public string? Body { get; init; }

    /// <summary>The assessment this recommendation is attached to. Required.</summary>
    public Guid AssessmentId { get; set; }

    /// <summary>The library recommendation it was derived from, or null when the library item was deleted.</summary>
    public Guid? LibraryRecommendationId { get; init; }

    /// <summary>The lifecycle state of this recommendation. New rows start in <see cref="RecommendationStatus.Draft"/>.</summary>
    public RecommendationStatus Status { get; set; } = RecommendationStatus.Draft;

    /// <summary>The employee who created the assessment recommendation.</summary>
    public Employee? Creator { get; set; }

    /// <summary>When the assessment recommendation was created.</summary>
    public DateTime? CreatedDate { get; init; }

    /// <summary>
    /// The implementation started when this recommendation was accepted. Null until the recommendation
    /// is <see cref="RecommendationStatus.Accepted"/>.
    /// </summary>
    public Implementation? Implementation { get; set; }

    /// <summary>Human display of the current status.</summary>
    public string FriendlyStatus => Status.Display;

    /// <summary>
    /// The lifecycle state commands that can currently act on this recommendation for the given user
    /// (for example Recommend, Accept, Reject), in workflow order.
    /// </summary>
    public IRecommendationStateCommand[] GetValidStateCommands(Employee currentUser)
    {
        IRecommendationStateCommand[] commands =
        [
            new DraftToRecommendedCommand(this, currentUser),
            new RecommendedToAcceptedCommand(this, currentUser),
            new RecommendedToRejectedCommand(this, currentUser)
        ];

        return commands.Where(command => command.IsValid()).ToArray();
    }

    /// <summary>The single status-transition path: sets <see cref="Status"/> to <paramref name="status"/>.</summary>
    public void ChangeStatus(RecommendationStatus status)
    {
        Status = status;
    }

    /// <summary>
    /// Ensures this recommendation has an implementation in the Not Started state, creating one if absent.
    /// Called when the recommendation is accepted; idempotent, so re-accepting never creates a second
    /// implementation. The resulting implementation is reachable via <see cref="Implementation"/>.
    /// </summary>
    public void StartImplementation()
    {
        Implementation ??= new Implementation
        {
            AssessmentRecommendationId = Id,
            Status = ImplementationStatus.NotStarted
        };
    }

    /// <summary>
    /// <c>true</c> when the recommendation is accepted and implementation progress may be tracked.
    /// </summary>
    public bool IsAccepted => Status.Equals(RecommendationStatus.Accepted);

    /// <summary>
    /// Sets the <see cref="Implementation.Status"/> when this recommendation is accepted. Throws
    /// <see cref="InvalidOperationException"/> when not accepted or when no implementation exists yet.
    /// </summary>
    public void SetImplementationStatus(ImplementationStatus status)
    {
        if (!IsAccepted)
        {
            throw new InvalidOperationException(
                $"Cannot set implementation status on a {nameof(AssessmentRecommendation)} that is {Status}, not {RecommendationStatus.Accepted}.");
        }

        if (Implementation is null)
        {
            throw new InvalidOperationException(
                $"Cannot set implementation status on a {nameof(AssessmentRecommendation)} with no {nameof(Implementation)}.");
        }

        Implementation.ChangeStatus(status);
    }

    /// <summary>
    /// Creates a new assessment recommendation derived from the given library item, copying pillar, title and
    /// body, recording the source id, and starting in Draft status with a fresh identifier.
    /// </summary>
    public static AssessmentRecommendation FromLibrary(Recommendation libraryItem) => new()
    {
        Id = Guid.NewGuid(),
        Pillar = libraryItem.Pillar,
        Title = libraryItem.Title,
        Body = libraryItem.Body,
        LibraryRecommendationId = libraryItem.Id,
        Status = RecommendationStatus.Draft
    };
}
