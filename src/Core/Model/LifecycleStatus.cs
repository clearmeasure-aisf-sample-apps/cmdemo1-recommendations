using System.Collections.Immutable;

namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>
/// Shared identity, display and lookup behavior for lifecycle status types such as
/// <see cref="RecommendationStatus"/> and <see cref="ImplementationStatus"/>:
/// <see cref="Code"/> is the database identity (SQL Server <c>nvarchar(3)</c>),
/// <see cref="Key"/> is the wire/JSON identity, and <see cref="FriendlyName"/> is the human display text.
/// Each derived type supplies its canonical instances via <c>GetAllItems</c>; a lifecycle always carries a
/// populated status, so there is no explicit empty state.
/// </summary>
// ReSharper disable MemberCanBePrivate.Global -- Code/Key/FriendlyName are public identity/display API for persistence and UI
// ReSharper disable MemberAccessedViaBase.Global -- members are accessed through derived status types
public abstract class LifecycleStatus(string code, string key, string friendlyName)
{
    /// <summary>Database/ORM identity (SQL Server <c>nvarchar(3)</c>).</summary>
    public string Code { get; } = code;

    /// <summary>Wire/JSON identity.</summary>
    public string Key { get; } = key;

    /// <summary>Display-only text.</summary>
    public string FriendlyName { get; } = friendlyName;

    /// <summary>The single display entry point for user-facing text.</summary>
    public string Display => FriendlyName;

    /// <summary>Equality by trimmed <see cref="Code"/> (ordinal).</summary>
    protected bool EqualsByCode(LifecycleStatus? other) =>
        string.Equals(other?.Code.Trim(), Code.Trim(), StringComparison.Ordinal);

    public override bool Equals(object? obj) => obj is LifecycleStatus status && EqualsByCode(status);

    public override int GetHashCode() => Code.Trim().GetHashCode();

    public override string ToString() => Display;

    /// <summary>
    /// Resolves a non-null status from <paramref name="lookup"/> by its trimmed key, throwing
    /// <see cref="ArgumentOutOfRangeException"/> when no entry matches. Callers guard against null first so this
    /// method carries a single lookup branch.
    /// </summary>
    protected static T Resolve<T>(string value, string parameterName, ImmutableDictionary<string, T> lookup)
        where T : LifecycleStatus
    {
        var normalized = value.Trim();
        return lookup.TryGetValue(normalized, out var match)
            ? match
            : throw new ArgumentOutOfRangeException(
                parameterName,
                $"{parameterName.ToUpperInvariant()} '{value}' is not a valid {parameterName} for {typeof(T).Name}");
    }
}
