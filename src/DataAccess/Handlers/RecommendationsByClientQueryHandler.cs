using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>
/// Returns assessment recommendations for one client account, newest first, then by title.
/// </summary>
public sealed class RecommendationsByClientQueryHandler(DataContext context) :
    IRequestHandler<RecommendationsByClientQuery, IReadOnlyList<RecommendationsByClient>>
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<RecommendationsByClient>> Handle(
        RecommendationsByClientQuery request,
        CancellationToken cancellationToken = default)
    {
        return await (
            from recommendation in context.Set<AssessmentRecommendation>().AsNoTracking()
            join assessment in context.Set<Assessment>() on recommendation.AssessmentId equals assessment.Id
            join client in context.Set<ClientAccount>()
                on EF.Property<Guid>(assessment, "ClientId") equals client.Id
            where client.Name == request.Client
            orderby recommendation.CreatedDate descending, recommendation.Title
            select new RecommendationsByClient(
                client.Name,
                recommendation.Title,
                recommendation.Body,
                recommendation.CreatedDate ?? DateTime.MinValue))
            .ToListAsync(cancellationToken);
    }
}