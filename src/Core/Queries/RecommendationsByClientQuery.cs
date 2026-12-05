using ClearMeasure.Bootcamp.Core.FeatureFlags;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>One assessment recommendation row on the by-client dashboard.</summary>
public record RecommendationsByClient(string Client, string Title, string? Description, DateTime CreatedDate);

/// <summary>
/// Returns the assessment recommendations for one client account, newest first, for the by-client dashboard.
/// </summary>
[RequiresFeature(FeatureFlagNames.RecommendationsDashboard)]
public record RecommendationsByClientQuery(string Client) : IRequest<IReadOnlyList<RecommendationsByClient>>, IRemotableRequest;