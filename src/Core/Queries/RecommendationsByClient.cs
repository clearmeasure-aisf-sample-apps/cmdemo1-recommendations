namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>One assessment recommendation row on the by-client dashboard.</summary>
public record RecommendationsByClient(string Client, string Title, string? Description, DateTime CreatedDate);
