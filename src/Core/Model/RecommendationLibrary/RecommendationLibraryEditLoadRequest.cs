namespace ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;

/// <summary>Input for loading the library item edit form.</summary>
public sealed record RecommendationLibraryEditLoadRequest(bool FeatureEnabled, Guid? ItemId, bool IsNew);
