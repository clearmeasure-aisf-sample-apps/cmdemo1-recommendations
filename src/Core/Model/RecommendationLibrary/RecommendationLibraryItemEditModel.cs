namespace ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;

/// <summary>Editable recommendation library item fields for create and update forms.</summary>
public sealed class RecommendationLibraryItemEditModel
{
    public string LibraryId { get; set; } = "";
    public string Pillar { get; set; } = "";
    public string Title { get; set; } = "";
    public string? Body { get; set; }
    public string DefaultPriority { get; set; } = "";
    public bool Active { get; set; } = true;
}
