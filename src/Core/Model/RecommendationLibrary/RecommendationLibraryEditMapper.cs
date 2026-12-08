namespace ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;

/// <summary>Maps recommendations and reference rows to edit form models.</summary>
public static class RecommendationLibraryEditMapper
{
    /// <summary>Creates defaults for a new library item.</summary>
    public static RecommendationLibraryItemEditModel CreateNew(IReadOnlyList<RecommendationLibraryOption> pillarOptions) =>
        new() { Pillar = pillarOptions.FirstOrDefault()?.Key ?? "P1", Active = true };

    /// <summary>Maps a persisted recommendation to an edit model, or null when missing.</summary>
    public static RecommendationLibraryItemEditModel? MapExisting(Recommendation? item) =>
        item is null
            ? null
            : new RecommendationLibraryItemEditModel
            {
                LibraryId = item.LibraryId,
                Pillar = item.Pillar,
                Title = item.Title,
                Body = item.Body,
                DefaultPriority = item.DefaultPriority ?? "",
                Active = item.Active,
            };
}
