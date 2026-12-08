using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>Recommendation library queries and delete guard (spec feature 3).</summary>
public class RecommendationHandler(DataContext context) :
    IRequestHandler<RecommendationsQuery, Recommendation[]>,
    IRequestHandler<DeleteRecommendationCommand, RecommendationResult>
{
    public async Task<Recommendation[]> Handle(RecommendationsQuery request,
        CancellationToken cancellationToken = default)
    {
        var recommendations = await context.Set<Recommendation>().AsNoTracking().ToListAsync(cancellationToken);
        return FilterAndOrder(recommendations, request.Pillar);
    }

    public Task<RecommendationResult> Handle(DeleteRecommendationCommand request,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(RecommendationResult.Failure(
            "Library items cannot be deleted; set the item inactive instead."));

    private static Recommendation[] FilterAndOrder(List<Recommendation> recommendations, string? pillar)
    {
        if (!string.IsNullOrWhiteSpace(pillar))
        {
            var trimmed = pillar.Trim();
            recommendations = recommendations
                .Where(row => row.Pillar.Equals(trimmed, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return recommendations
            .OrderBy(row => row.Pillar, StringComparer.OrdinalIgnoreCase)
            .ThenBy(row => row.LibraryId, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}
