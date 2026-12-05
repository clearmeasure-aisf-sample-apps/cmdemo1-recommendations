using System.Linq.Expressions;
using ClearMeasure.Bootcamp.Core.Model;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Shared assessment-recommendation predicates for handlers and tests.
/// </summary>
public static class AssessmentRecommendationSpecifications
{
    /// <summary>Open recommendations that can appear on the stale list.</summary>
    public static Expression<Func<AssessmentRecommendation, bool>> OpenForProgress { get; } =
        recommendation =>
            recommendation.Current
            && (recommendation.Status == RecommendationStatus.Recommended
                || recommendation.Status == RecommendationStatus.Accepted);

    /// <summary>
    /// Open recommendations whose effective last-progressed instant is at least
    /// <see cref="AssessmentRecommendation.StaleThreshold"/> before <paramref name="utcNow"/>.
    /// </summary>
    public static Expression<Func<AssessmentRecommendation, bool>> Stale(DateTime utcNow) =>
        recommendation =>
            recommendation.Current
            && (recommendation.Status == RecommendationStatus.Recommended
                || recommendation.Status == RecommendationStatus.Accepted)
            && (recommendation.LastProgressedDate ?? recommendation.CreatedDate ?? DateTime.MinValue)
            <= utcNow - AssessmentRecommendation.StaleThreshold;

    /// <summary>In-memory stale check for tests.</summary>
    public static bool IsStale(AssessmentRecommendation recommendation, DateTime utcNow) =>
        recommendation.IsStale(utcNow);
}