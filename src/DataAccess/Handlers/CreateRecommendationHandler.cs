using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Services;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using MediatR;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>Creates recommendation library items (administrator only).</summary>
public class CreateRecommendationHandler(DataContext context, IUserSession userSession) :
    IRequestHandler<CreateRecommendationCommand, RecommendationResult>
{
    public Task<RecommendationResult> Handle(
        CreateRecommendationCommand request,
        CancellationToken cancellationToken = default) =>
        RecommendationLibraryWrites.CreateAsync(context, userSession, request, cancellationToken);
}
