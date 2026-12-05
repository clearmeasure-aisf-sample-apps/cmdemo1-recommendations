using ClearMeasure.Bootcamp.Core.Model;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>EF filters for <see cref="AssessmentRecommendationDashboardQuery"/>.</summary>
public static class AssessmentRecommendationDashboardFilters
{
    /// <summary>Applies optional lifecycle and implementation filters from the dashboard query.</summary>
    public static IQueryable<AssessmentRecommendation> Apply(
        IQueryable<AssessmentRecommendation> query,
        AssessmentRecommendationDashboardQuery request)
    {
        if (request.LifecycleKey is { Length: > 0 } lifecycleKey)
        {
            var lifecycle = RecommendationStatus.FromKey(lifecycleKey);
            query = query.Where(recommendation => recommendation.Status == lifecycle);
        }

        if (request.ImplementationKey is { Length: > 0 } implementationKey)
        {
            var implementation = ImplementationStatus.FromKey(implementationKey);
            query = query.Where(recommendation => recommendation.ImplementationProgress == implementation);
        }

        return query;
    }
}
