namespace ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;

/// <summary>Outcome of a library item save.</summary>
public sealed record RecommendationLibraryEditSaveState(string? Message, Guid? NavigateToCreatedItemId);
