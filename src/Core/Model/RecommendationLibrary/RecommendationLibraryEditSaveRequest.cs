namespace ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;

/// <summary>Input for persisting a library edit form from the UI.</summary>
public sealed record RecommendationLibraryEditSaveRequest(
    RecommendationLibraryItemEditModel? Model,
    bool CanEdit,
    bool IsNew,
    Guid? ItemId);
