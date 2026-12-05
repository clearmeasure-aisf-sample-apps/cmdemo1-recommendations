using ClearMeasure.Bootcamp.Core.FeatureFlags;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Returns the assessment recommendations for one client account, newest first, for the by-client dashboard.
/// </summary>
[RequiresFeature(FeatureFlagNames.RecommendationsDashboard)]
public record RecommendationsByClientQuery(string Client) : IRequest<IReadOnlyList<RecommendationsByClient>>, IRemotableRequest;
