using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.FieldRules;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Services;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>Updates recommendation library items (administrator only).</summary>
public class UpdateRecommendationHandler(DataContext context, IUserSession userSession) :
    IRequestHandler<UpdateRecommendationCommand, RecommendationResult>
{
    public async Task<RecommendationResult> Handle(
        UpdateRecommendationCommand request,
        CancellationToken cancellationToken = default)
    {
        if (RecommendationLibraryWriteAuthorization.TryGetDeniedResult(
                await userSession.GetCurrentUserAsync()) is { } denied)
        {
            return denied;
        }

        var recommendation = await context.Set<Recommendation>()
            .SingleOrDefaultAsync(row => row.Id == request.Id, cancellationToken);
        if (recommendation is null)
        {
            return RecommendationResult.Failure("Recommendation not found.");
        }

        if (RecommendationShapeRule.ValidateForUpdate(request.Content) is { } failure)
        {
            return RecommendationResult.Failure(failure);
        }

        RecommendationLibraryWrites.ApplyUpdate(recommendation, request);
        await context.SaveChangesAsync(cancellationToken);
        return RecommendationResult.Success(request.Id, $"Library item '{recommendation.LibraryId}' updated.");
    }
}
