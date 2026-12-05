using ClearMeasure.Bootcamp.Core.Model;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>EF filters for <see cref="AssessmentRecommendationDashboardQuery"/>.</summary>
public static class AssessmentRecommendationDashboardFilters
{
    /// <summary>Applies optional lifecycle and implementation filters from the dashboard query.</summary>
    public static IQueryable<AssessmentRecommendation> Apply(
        IQueryable<AssessmentRecommendation> query,
        AssessmentRecommendationDashboardQuery request) =>
        FilterByImplementation(FilterByLifecycle(query, request), request);

    private static IQueryable<AssessmentRecommendation> FilterByLifecycle(
        IQueryable<AssessmentRecommendation> query,
        AssessmentRecommendationDashboardQuery request)
    {
        if (request.LifecycleKey is not { Length: > 0 } lifecycleKey)
        {
            return query;
        }

        var lifecycle = RecommendationStatus.FromKey(lifecycleKey);
        return query.Where(recommendation => recommendation.Status == lifecycle);
    }

    private static IQueryable<AssessmentRecommendation> FilterByImplementation(
        IQueryable<AssessmentRecommendation> query,
        AssessmentRecommendationDashboardQuery request)
    {
        if (request.ImplementationKey is not { Length: > 0 } implementationKey)
        {
            return query;
        }

        var implementation = ImplementationStatus.FromKey(implementationKey);
        return query.Where(recommendation => recommendation.ImplementationProgress == implementation);
    }
}
