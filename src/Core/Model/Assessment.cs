namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>An assessment performed for a client account.</summary>
public class Assessment : EntityBase<Assessment>
{
    /// <summary>Entity identifier (assigned by the database).</summary>
    public override Guid Id { get; set; }

    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 4000;

    /// <summary>The owning client account. Required.</summary>
    public ClientAccount? Client { get; init; }

    /// <summary>The assessment title. Required, at most <see cref="TitleMaxLength"/> characters.</summary>
    public string Title { get; init; } = "";

    /// <summary>Free-text description of the assessment. Optional, at most <see cref="DescriptionMaxLength"/> characters.</summary>
    public string? Description { get; init; }

    /// <summary>The current lifecycle state of the assessment.</summary>
    public AssessmentStatus Status { get; init; } = AssessmentStatus.Draft;

    /// <summary>The date and time the assessment was created.</summary>
    public DateTime CreatedDate { get; init; }

    /// <summary>The date and time the assessment was last updated, if any.</summary>
    public DateTime? UpdatedDate { get; init; }

    /// <summary>The recommendations attached to this assessment, derived from library items.</summary>
    public List<AssessmentRecommendation> Recommendations { get; } = [];

    /// <summary>True when the assessment can still receive recommendations (not Closed).</summary>
    public bool IsOpen() => Status != AssessmentStatus.Closed;
}
