namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>
/// Who owns implementation of a recommendation once it has been accepted: the client's own
/// in-house team, or Clear Measure against a deal/engagement reference. A Clear Measure owner
/// must carry a deal reference; a client in-house owner carries none.
/// </summary>
public sealed class ImplementationOwner : IEquatable<ImplementationOwner>
{
    /// <summary>
    /// Maximum length of a deal/engagement reference (for example "ENG-2044").
    /// </summary>
    public const int DealReferenceMaxLength = 100;

    /// <summary>
    /// The canonical client in-house owner: no deal reference applies.
    /// </summary>
    public static readonly ImplementationOwner ClientInHouse = new(ImplementationOwnerKind.ClientInHouse, null);

    private ImplementationOwner(ImplementationOwnerKind kind, string? dealReference)
    {
        Kind = kind;
        DealReference = dealReference;
    }

    /// <summary>
    /// The kind of implementation owner.
    /// </summary>
    public ImplementationOwnerKind Kind { get; }

    /// <summary>
    /// The deal/engagement reference (for example "ENG-2044"). Present only when
    /// <see cref="Kind"/> is <see cref="ImplementationOwnerKind.ClearMeasure"/>; null otherwise.
    /// </summary>
    public string? DealReference { get; }

    /// <summary>
    /// True when implementation is owned by the client's in-house team.
    /// </summary>
    public bool IsClientInHouse => Kind == ImplementationOwnerKind.ClientInHouse;

    /// <summary>
    /// True when implementation is owned by Clear Measure.
    /// </summary>
    public bool IsClearMeasure => Kind == ImplementationOwnerKind.ClearMeasure;

    /// <summary>
    /// Creates a Clear Measure owner for <paramref name="dealReference"/>. The reference must be
    /// non-blank and at most <see cref="DealReferenceMaxLength"/> characters; a Clear Measure
    /// owner without a deal reference is rejected.
    /// </summary>
    public static ImplementationOwner ClearMeasure(string dealReference)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dealReference);

        var trimmed = dealReference.Trim();
        if (trimmed.Length > DealReferenceMaxLength)
        {
            throw new ArgumentOutOfRangeException(
                nameof(dealReference),
                $"Deal reference cannot exceed {DealReferenceMaxLength} characters.");
        }

        return new ImplementationOwner(ImplementationOwnerKind.ClearMeasure, trimmed);
    }

    /// <summary>
    /// Builds an owner from a persisted kind and deal reference without re-validating the reference
    /// length. A Clear Measure kind with a null reference yields an owner whose reference is null;
    /// this is a read path and is never used to create new owners (use the factories instead).
    /// </summary>
    internal static ImplementationOwner? FromPersisted(ImplementationOwnerKind? kind, string? dealReference)
    {
        if (kind is null)
        {
            return null;
        }

        return kind == ImplementationOwnerKind.ClientInHouse
            ? ClientInHouse
            : new ImplementationOwner(ImplementationOwnerKind.ClearMeasure, dealReference);
    }

    /// <summary>
    /// The user-facing ownership text: "Client in-house" for a client owner, or
    /// "Clear Measure (ENG-2044)" for a Clear Measure owner. A Clear Measure owner with no stored
    /// reference renders as "Clear Measure".
    /// </summary>
    public string Display => IsClientInHouse ? ClientInHouseDisplay : FormatClearMeasureDisplay();

    public override string ToString() => Display;

    private static string ClientInHouseDisplay => "Client in-house";

    private string FormatClearMeasureDisplay() =>
        DealReference is null ? "Clear Measure" : $"Clear Measure ({DealReference})";

    /// <inheritdoc />
    public bool Equals(ImplementationOwner? other)
    {
        if (other is null)
        {
            return false;
        }

        return ReferenceEquals(this, other) || SameValuesAs(other);
    }

    private bool SameValuesAs(ImplementationOwner other) =>
        Kind == other.Kind &&
        string.Equals(DealReference, other.DealReference, StringComparison.Ordinal);

    public override bool Equals(object? obj) => Equals(obj as ImplementationOwner);

    public override int GetHashCode() => HashCode.Combine(Kind, DealReference);

    public static bool operator ==(ImplementationOwner? left, ImplementationOwner? right) =>
        left?.Equals(right) ?? right is null;

    public static bool operator !=(ImplementationOwner? left, ImplementationOwner? right) =>
        !(left == right);
}
