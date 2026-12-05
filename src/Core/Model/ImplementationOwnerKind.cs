namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>
/// The kind of team that owns implementation of a recommendation. Stored as a tinyint.
/// </summary>
public enum ImplementationOwnerKind
{
    /// <summary>The client's own in-house team owns implementation.</summary>
    ClientInHouse = 1,

    /// <summary>Clear Measure owns implementation against a deal/engagement reference.</summary>
    ClearMeasure = 2
}
