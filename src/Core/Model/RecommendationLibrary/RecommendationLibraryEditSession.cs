using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Services;

namespace ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;

/// <summary>Loads and saves recommendation library edit page state.</summary>
public static class RecommendationLibraryEditSession
{
    /// <summary>Loads edit form state for a new or existing library item.</summary>
    public static async Task<RecommendationLibraryEditPageState> LoadAsync(
        IUserSession userSession,
        IBus bus,
        RecommendationLibraryEditLoadRequest request)
    {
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

    /// <summary>Persists when the form model exists and the user can edit; otherwise null.</summary>
    public static async Task<RecommendationLibraryEditSaveState?> SaveWhenAllowedAsync(
        IBus bus,
        RecommendationLibraryEditSaveRequest request)
    {
        if (request.Model is null || !request.CanEdit)
        {
            return null;
        }

        return await SaveAsync(bus, request.Model, request.IsNew, request.ItemId);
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
