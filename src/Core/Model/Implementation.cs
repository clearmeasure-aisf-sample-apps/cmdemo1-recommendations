// ReSharper disable UnusedMember.Global -- EF-persisted model and public API; consumers (DataAccess/UI) land with wiring
// ReSharper disable AutoPropertyCanBeMadeGetOnly.Global -- settable model property required by EF binding
// ReSharper disable MemberCanBePrivate.Global -- EF-bound properties must stay public
// ReSharper disable UnusedAutoPropertyAccessor.Global -- EF-bound FK/properties get accessors required when persistence lands
namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>
/// The work that implements an accepted <see cref="AssessmentRecommendation"/>. Created in the Not Started state
/// when the recommendation is accepted, and progressed independently thereafter.
/// </summary>
public class Implementation : EntityBase<Implementation>
{
    /// <summary>Foreign key to the owning <see cref="AssessmentRecommendation"/>.</summary>
    public Guid AssessmentRecommendationId { get; set; }

    /// <summary>The assessment recommendation this implementation realizes.</summary>
    public AssessmentRecommendation? AssessmentRecommendation { get; set; }

    /// <summary>Lifecycle status. Defaults to <see cref="ImplementationStatus.NotStarted"/>.</summary>
    public ImplementationStatus Status { get; set; } = ImplementationStatus.NotStarted;

    public DateTime? CreatedDate { get; set; }

    /// <summary>Human display of the current status.</summary>
    public string FriendlyStatus => Status.Display;

    /// <summary>The single status-transition path: sets <see cref="Status"/> to <paramref name="status"/>.</summary>
    public void ChangeStatus(ImplementationStatus status)
    {
        Status = status;
    }

    public override Guid Id { get; set; }

    public override string ToString() => "Implementation " + Id;
}
