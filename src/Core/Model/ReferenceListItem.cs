namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>
/// One selectable value in a reference list. <see cref="ItemKey"/> is stored on records;
/// <see cref="DisplayLabel"/> is shown in the UI and may be renamed by an Administrator (pillars).
/// </summary>
public class ReferenceListItem
{
    /// <summary>Maximum length of <see cref="ListKey"/> and <see cref="ItemKey"/>.</summary>
    public const int KeyMaxLength = 50;

    /// <summary>Maximum length of <see cref="DisplayLabel"/>.</summary>
    public const int DisplayLabelMaxLength = 200;

    /// <summary>Which list this row belongs to (<see cref="ReferenceListKeys"/>).</summary>
    public string ListKey { get; init; } = null!;

    /// <summary>Stable code stored on domain records (for example pillar <c>P1</c>).</summary>
    public string ItemKey { get; init; } = null!;

    /// <summary>User-visible label (Administrator may edit pillar labels).</summary>
    public string DisplayLabel { get; set; } = null!;

    /// <summary>Sort position within the list (lowest first).</summary>
    public int SortOrder { get; init; }

    /// <summary>Optional semantics for account and opportunity stages.</summary>
    public ReferenceListItemSemantics Semantics { get; set; }
}
