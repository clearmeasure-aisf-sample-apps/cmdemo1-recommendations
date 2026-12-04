using System.Collections.Immutable;

namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>
/// Recommendation lifecycle status identity: Draft → Recommended → Accepted | Rejected.
/// Accepting a recommendation starts an implementation in the Not Started state.
/// </summary>
// ReSharper disable UnusedMember.Global -- canonical status instances and lookup entry points are public API for persistence/UI
// ReSharper disable MemberAccessedViaBase.Global -- identity members are accessed through derived status types
public sealed class RecommendationStatus : LifecycleStatus, IEquatable<RecommendationStatus>
{
    /// <summary>Draft: the recommendation has been created but not yet put forward.</summary>
    public static readonly RecommendationStatus Draft = new("DRF", "Draft", "Draft");

    /// <summary>Recommended: the draft has been put forward for a decision.</summary>
    public static readonly RecommendationStatus Recommended = new("REC", "Recommended", "Recommended");

    /// <summary>Accepted: the recommendation was approved; an implementation is started.</summary>
    public static readonly RecommendationStatus Accepted = new("ACC", "Accepted", "Accepted");

    /// <summary>Rejected: the recommendation was declined.</summary>
    public static readonly RecommendationStatus Rejected = new("REJ", "Rejected", "Rejected");

    private static readonly ImmutableDictionary<string, RecommendationStatus> CodeLookup =
        GetAllItems().ToImmutableDictionary(status => status.Code, StringComparer.Ordinal);

    private static readonly ImmutableDictionary<string, RecommendationStatus> KeyLookup =
        GetAllItems().ToImmutableDictionary(status => status.Key, StringComparer.OrdinalIgnoreCase);

    /// <summary>All populated statuses in lifecycle order (Draft, Recommended, Accepted, Rejected).</summary>
    public static IReadOnlyList<RecommendationStatus> GetAllItems() => [Draft, Recommended, Accepted, Rejected];

    /// <inheritdoc />
    public bool Equals(RecommendationStatus? other) => EqualsByCode(other);

    /// <summary>Resolves a status by its trimmed <see cref="LifecycleStatus.Code"/> (exact ordinal match).</summary>
    public static RecommendationStatus FromCode(string? code) =>
        code is null ? throw new ArgumentNullException(nameof(code)) : Resolve(code, nameof(code), CodeLookup);

    /// <summary>Resolves a status by its <see cref="LifecycleStatus.Key"/> (case-insensitive match).</summary>
    public static RecommendationStatus FromKey(string? key) =>
        key is null ? throw new ArgumentNullException(nameof(key)) : Resolve(key, nameof(key), KeyLookup);

    private RecommendationStatus(string code, string key, string friendlyName)
        : base(code, key, friendlyName)
    {
    }
}
