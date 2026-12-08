using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Services;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using MediatR;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>Updates recommendation library items (administrator only).</summary>
public class UpdateRecommendationHandler(DataContext context, IUserSession userSession) :
    IRequestHandler<UpdateRecommendationCommand, RecommendationResult>
{
    public Task<RecommendationResult> Handle(
        UpdateRecommendationCommand request,
        CancellationToken cancellationToken = default) =>
        RecommendationLibraryWrites.UpdateAsync(context, userSession, request, cancellationToken);
}
