using ClearMeasure.Bootcamp.Core.Model.FieldRules;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Services;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using MediatR;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>Creates recommendation library items (administrator only).</summary>
public class CreateRecommendationHandler(DataContext context, IUserSession userSession) :
    IRequestHandler<CreateRecommendationCommand, RecommendationResult>
{
    public async Task<RecommendationResult> Handle(
        CreateRecommendationCommand request,
        CancellationToken cancellationToken = default)
    {
        if (await DeniedAsync() is { } denied)
        {
            return denied;
        }

        var owner = await userSession.GetCurrentUserAsync();
        if (owner is null)
        {
            return RecommendationResult.Failure(RecommendationLibraryMessages.CurrentUserMissing);
        }

        var existingIds = await RecommendationLibraryWrites.LoadLibraryIds(context, cancellationToken);
        if (RecommendationLibraryWrites.ValidateCreate(request, existingIds) is { } failure)
        {
            return RecommendationResult.Failure(failure);
        }

        var recommendation = RecommendationLibraryWrites.AddEntity(context, request, owner.Id);
        await context.SaveChangesAsync(cancellationToken);
        return RecommendationResult.Success(recommendation.Id, $"Library item '{recommendation.LibraryId}' created.");
    }

    private async Task<RecommendationResult?> DeniedAsync() =>
        RecommendationLibraryWriteAuthorization.TryGetDeniedResult(await userSession.GetCurrentUserAsync());
}
