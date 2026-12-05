using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>
/// Returns stale assessment recommendations, using <see cref="TimeProvider"/> for the current UTC instant.
/// </summary>
public sealed class StaleAssessmentRecommendationsQueryHandler(DataContext context, TimeProvider timeProvider)
    : IRequestHandler<StaleAssessmentRecommendationsQuery, AssessmentRecommendation[]>
{
    /// <inheritdoc />
    public async Task<AssessmentRecommendation[]> Handle(
        StaleAssessmentRecommendationsQuery request,
        CancellationToken cancellationToken = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var results = await context.Set<AssessmentRecommendation>()
            .AsNoTracking()
            .Where(AssessmentRecommendationSpecifications.Stale(now))
            .OrderBy(recommendation => recommendation.LastProgressedDate ?? recommendation.CreatedDate)
            .ThenBy(recommendation => recommendation.Title)
            .ToListAsync(cancellationToken);

        return results.ToArray();
    }
}