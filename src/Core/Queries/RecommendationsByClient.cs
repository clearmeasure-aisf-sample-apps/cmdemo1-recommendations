namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// One assessment recommendation on the by-client dashboard.
/// </summary>
/// <param name="Client">The client account the recommendation belongs to.</param>
/// <param name="Title">Short title of the recommendation.</param>
/// <param name="Description">Optional detail text; null when unset.</param>
/// <param name="CreatedDate">When the recommendation was created (UTC).</param>
public record RecommendationsByClient(
    string Client,
    string Title,
    string? Description,
    DateTime CreatedDate);