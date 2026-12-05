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

    /// <summary>
    /// A recommendation that has not progressed within this many days appears on the stale list.
    /// </summary>
    public const int StaleThresholdDays = 30;

    /// <summary>The default stale threshold as a <see cref="TimeSpan"/>.</summary>
    public static TimeSpan StaleThreshold { get; } = TimeSpan.FromDays(StaleThresholdDays);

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
    /// UTC instant of the most recent lifecycle or implementation progress. When unset, staleness uses
    /// <see cref="CreatedDate"/>.
    /// </summary>
    public DateTime? LastProgressedDate { get; set; }

    /// <summary>
    /// Persisted implementation progress for dashboard queries. Set when the recommendation is accepted.
    /// </summary>
    public ImplementationStatus? ImplementationProgress { get; set; }

    /// <summary>
    /// The implementation started when this recommendation was accepted. Null until the recommendation
    /// is <see cref="RecommendationStatus.Accepted"/>.
    /// </summary>
    public Implementation? Implementation { get; set; }

    /// <summary>True while this row is the active recommendation for its subject after reassessment.</summary>
    public bool Current { get; set; } = true;

    /// <summary>Id of the replacement row that supersedes this one; null until superseded.</summary>
    public Guid? SupersededById { get; set; }

    /// <summary>The replacement this row points at, or null when not yet superseded.</summary>
    public AssessmentRecommendation? SupersededBy { get; set; }

    /// <summary>True when a later reassessment has superseded this recommendation.</summary>
    public bool IsSuperseded => SupersededById.HasValue;

    /// <summary>Human display of the current status.</summary>
    public string FriendlyStatus => Status.Display;

    /// <summary>The latest recorded progress instant, falling back to <see cref="CreatedDate"/>.</summary>
    public DateTime EffectiveLastProgressed => LastProgressedDate ?? CreatedDate ?? DateTime.MinValue;

    /// <summary>True while the recommendation can still progress (recommended or accepted, not rejected).</summary>
    private bool IsOpenForProgress() =>
        Status.Equals(RecommendationStatus.Recommended) || Status.Equals(RecommendationStatus.Accepted);

    /// <summary>
    /// True when the recommendation is open for progress and has not progressed within
    /// <see cref="StaleThreshold"/>.
    /// </summary>
    public bool IsStale(DateTime utcNow) =>
        Current && IsOpenForProgress() && utcNow - EffectiveLastProgressed >= StaleThreshold;

    /// <summary>Records that this recommendation progressed at the given UTC instant.</summary>
    public void RecordProgress(DateTime progressedAt) => LastProgressedDate = progressedAt;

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
    public void ChangeStatus(RecommendationStatus status) => Status = status;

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

        ImplementationProgress = ImplementationStatus.NotStarted;
    }

    /// <summary>
    /// Sets the <see cref="Implementation.Status"/> when this recommendation is accepted. Throws
    /// <see cref="InvalidOperationException"/> when not accepted or when no implementation exists yet.
    /// </summary>
    public void SetImplementationStatus(ImplementationStatus status)
    {
        if (!Status.Equals(RecommendationStatus.Accepted))
        {
            throw new InvalidOperationException(
                $"Cannot set implementation status on a {nameof(AssessmentRecommendation)} that is {Status}, not {RecommendationStatus.Accepted}.");
        }

        Implementation ??= new Implementation
        {
            AssessmentRecommendationId = Id,
            Status = ImplementationStatus.NotStarted
        };

        Implementation.ChangeStatus(status);
        ImplementationProgress = status;
    }

    /// <summary>
    /// Marks this recommendation as superseded by <paramref name="replacement"/>: it is no longer current and
    /// points at the replacement. The prior row is retained; only <see cref="Current"/> and
    /// <see cref="SupersededBy"/> change.
    /// </summary>
    public void SupersedeBy(AssessmentRecommendation replacement)
    {
        Current = false;
        SupersededById = replacement.Id;
        SupersededBy = replacement;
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
