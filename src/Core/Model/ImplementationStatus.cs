using System.Collections.Immutable;

namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>
/// Implementation lifecycle status identity for accepted recommendations: NotStarted, InProgress,
/// Blocked, Completed, or Abandoned. An implementation is
/// created in the Not Started state when its recommendation is accepted and progressed independently.
/// </summary>
// ReSharper disable MemberCanBePrivate.Global -- canonical status instances and enumeration are public API for persistence/UI
// ReSharper disable UnusedMember.Global -- FromCode/FromKey are the public lookup entry points for persistence/UI
// ReSharper disable MemberAccessedViaBase.Global -- identity members are accessed through derived status types
public sealed class ImplementationStatus : LifecycleStatus, IEquatable<ImplementationStatus>
{
    /// <summary>Not Started: the implementation was created (when its recommendation was accepted) but work has not begun.</summary>
    public static readonly ImplementationStatus NotStarted = new("NST", "NotStarted", "Not Started");

    /// <summary>In Progress: implementation work is underway.</summary>
    public static readonly ImplementationStatus InProgress = new("INP", "InProgress", "In Progress");

    /// <summary>Blocked: implementation work cannot proceed until a blocker is cleared.</summary>
    public static readonly ImplementationStatus Blocked = new("BLK", "Blocked", "Blocked");

    /// <summary>Completed: the implementation finished successfully.</summary>
    public static readonly ImplementationStatus Completed = new("CPL", "Completed", "Completed");

    /// <summary>Abandoned: the implementation was stopped without completion.</summary>
    public static readonly ImplementationStatus Abandoned = new("ABN", "Abandoned", "Abandoned");

    private static readonly ImmutableDictionary<string, ImplementationStatus> CodeLookup =
        GetAllItems().ToImmutableDictionary(status => status.Code, StringComparer.Ordinal);

    private static readonly ImmutableDictionary<string, ImplementationStatus> KeyLookup =
        GetAllItems().ToImmutableDictionary(status => status.Key, StringComparer.OrdinalIgnoreCase);

    /// <summary>All populated statuses in lifecycle order.</summary>
    public static IReadOnlyList<ImplementationStatus> GetAllItems() =>
        [NotStarted, InProgress, Blocked, Completed, Abandoned];

    /// <inheritdoc />
    public bool Equals(ImplementationStatus? other) => EqualsByCode(other);

    /// <summary>Resolves a status by its trimmed <see cref="LifecycleStatus.Code"/> (exact ordinal match).</summary>
    public static ImplementationStatus FromCode(string? code) =>
        code is null ? throw new ArgumentNullException(nameof(code)) : Resolve(code, nameof(code), CodeLookup);

    /// <summary>Resolves a status by its <see cref="LifecycleStatus.Key"/> (case-insensitive match).</summary>
    public static ImplementationStatus FromKey(string? key) =>
        key is null ? throw new ArgumentNullException(nameof(key)) : Resolve(key, nameof(key), KeyLookup);

    private ImplementationStatus(string code, string key, string friendlyName)
        : base(code, key, friendlyName)
    {
    }
}
