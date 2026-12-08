namespace ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;

/// <summary>Builds command content records from edit models.</summary>
public static class RecommendationLibraryItemContentFactory
{
    /// <summary>Maps an edit model to library command content.</summary>
    public static RecommendationLibraryItemContent FromEditModel(RecommendationLibraryItemEditModel model) =>
        new(
            model.Title,
            model.Body,
            string.IsNullOrWhiteSpace(model.DefaultPriority) ? null : model.DefaultPriority,
            model.Active);
}
