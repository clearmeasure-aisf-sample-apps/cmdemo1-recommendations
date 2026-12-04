namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>
/// A reusable recommendation in the library, grouped by pillar (for example Delivery or Architecture).
/// </summary>
public class Recommendation : EntityBase<Recommendation>
{
    /// <summary>
    /// Maximum length of <see cref="Pillar"/>.
    /// </summary>
    public const int PillarMaxLength = 50;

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

    /// <summary>
    /// The pillar this recommendation belongs to, such as Delivery or Architecture.
    /// </summary>
    public string Pillar { get; set; }

    /// <summary>
    /// Short summary of the recommendation. Unique per pillar ignoring case.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// Optional detailed text of the recommendation.
    /// </summary>
    public string? Body { get; set; }
}
