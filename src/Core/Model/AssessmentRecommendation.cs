namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>
/// A recommendation attached to an assessment, derived from a library <see cref="Recommendation"/>. The
/// pillar, title and body are copied at creation time; later edits to the library item do not change it.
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
    public RecommendationStatus Status { get; init; } = RecommendationStatus.Draft;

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
