// ReSharper disable PropertyCanBeMadeInitOnly.Global -- Qodana P5 (#9440): EF Core materialization requires mutable setters
namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>
/// A reusable recommendation in the library (spec section 2.4), grouped by pillar item key (P1–P5).
/// </summary>
public class Recommendation : EntityBase<Recommendation>
{
    /// <summary>Maximum length of <see cref="LibraryId"/> (for example P1-001).</summary>
    public const int LibraryIdMaxLength = 20;

    /// <summary>
    /// Maximum length of <see cref="Pillar"/> (pillar reference-list item key, for example P1).
    /// </summary>
    public const int PillarMaxLength = 20;

    /// <summary>Maximum length of <see cref="DefaultPriority"/> item key.</summary>
    public const int DefaultPriorityMaxLength = 20;

    /// <summary>
    /// Maximum length of <see cref="Title"/>.
    /// </summary>
    public const int TitleMaxLength = 200;

    /// <summary>
    /// Maximum length of <see cref="Body"/>.
    /// </summary>
    public const int BodyMaxLength = 4000;

    /// <summary>
    /// Creates an empty recommendation. Used by EF Core and serialization.
    /// </summary>
    public Recommendation()
    {
        Pillar = null!;
        Title = null!;
    }

    /// <summary>
    /// Unique identifier of the recommendation.
    /// </summary>
    public override Guid Id { get; set; }

    /// <summary>Unique library identifier coded by pillar (for example P1-001).</summary>
    public string LibraryId { get; init; } = "";

    /// <summary>Pillar reference-list item key (P1–P5).</summary>
    public string Pillar { get; set; }

    /// <summary>Library item name (standard title).</summary>
    public string Title { get; set; }

    /// <summary>Standard description copied into client recommendations.</summary>
    public string? Body { get; set; }

    /// <summary>Optional default priority item key (High, Medium, Low).</summary>
    public string? DefaultPriority { get; set; }

    /// <summary>When false, the item is retired and cannot be picked from the library.</summary>
    public bool Active { get; set; } = true;

    /// <summary>Record owner (library administrator accountability).</summary>
    public Guid RecordOwnerId { get; set; }

    /// <summary>Navigation to <see cref="RecordOwnerId"/>.</summary>
    public Employee? RecordOwner { get; init; }
}
