using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Services;

namespace ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;

/// <summary>Loads and saves recommendation library edit page state.</summary>
public static class RecommendationLibraryEditSession
{
    /// <summary>Loads edit form state for a new or existing library item.</summary>
    public static async Task<RecommendationLibraryEditPageState?> LoadAsync(
        IUserSession userSession,
        IBus bus,
        RecommendationLibraryEditLoadRequest request)
    {
        if (!request.FeatureEnabled)
        {
            return null;
        }

        var user = await userSession.GetCurrentUserAsync();
        var canEdit = user is { Profile: UserProfile.Administrator };
        var pillarRows = await bus.Send(new ReferenceListQuery(ReferenceListKeys.Pillar));
        var priorityRows = await bus.Send(new ReferenceListQuery(ReferenceListKeys.Priority));
        var pillarOptions = pillarRows.Select(row => new RecommendationLibraryOption(row.ItemKey, row.DisplayLabel)).ToList();
        var priorityOptions = priorityRows.Select(row => new RecommendationLibraryOption(row.ItemKey, row.DisplayLabel)).ToList();
        var model = request.IsNew
            ? RecommendationLibraryEditMapper.CreateNew(pillarOptions)
            : RecommendationLibraryEditMapper.MapExisting(
                (await bus.Send(new RecommendationsQuery())).FirstOrDefault(row => row.Id == request.ItemId));
        return new RecommendationLibraryEditPageState(canEdit, pillarOptions, priorityOptions, model);
    }

    /// <summary>Persists a library item create or update.</summary>
    public static async Task<RecommendationLibraryEditSaveState> SaveAsync(
        IBus bus,
        RecommendationLibraryItemEditModel model,
        bool isNew,
        Guid? itemId)
    {
        var content = RecommendationLibraryItemContentFactory.FromEditModel(model);
        RecommendationResult result = isNew
            ? await bus.Send(new CreateRecommendationCommand(model.LibraryId, model.Pillar, content))
            : await bus.Send(new UpdateRecommendationCommand(itemId!.Value, content));
        var navigateToCreated = RecommendationLibraryNavigationRules.ShouldNavigateToCreatedItem(result, isNew);
        return new RecommendationLibraryEditSaveState(result.Message, navigateToCreated ? result.Id : null);
    }
}
