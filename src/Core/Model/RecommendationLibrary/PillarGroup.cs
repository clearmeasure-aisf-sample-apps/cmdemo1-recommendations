namespace ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;

/// <summary>Recommendations in one pillar for library list rendering.</summary>
public sealed record PillarGroup(string PillarKey, string PillarLabel, Recommendation[] Items);
