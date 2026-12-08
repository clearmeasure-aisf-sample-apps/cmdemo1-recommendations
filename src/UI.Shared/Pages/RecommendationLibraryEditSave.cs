using ClearMeasure.Bootcamp.Core;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using Microsoft.AspNetCore.Components;

namespace ClearMeasure.Bootcamp.UI.Shared.Pages;

internal static class RecommendationLibraryEditSave
{
    internal static async Task<RecommendationResult> SaveAsync(
        IBus bus,
        RecommendationLibraryEdit.EditModel model,
        bool isNew,
        Guid? itemId)
    {
        var content = BuildContent(model);
        return isNew
            ? await bus.Send(new CreateRecommendationCommand(model.LibraryId, model.Pillar, content))
            : await bus.Send(new UpdateRecommendationCommand(itemId!.Value, content));
    }

    internal static void NavigateAfterSave(NavigationManager navigation, RecommendationResult result, bool isNew)
    {
        if (!ShouldNavigateToCreatedItem(result, isNew))
        {
            return;
        }

        navigation.NavigateTo($"recommendations/library/{result.Id}");
    }

    internal static bool ShouldNavigateToCreatedItem(RecommendationResult result, bool isNew) =>
        isNew && HasCreatedItemId(result);

    internal static bool HasCreatedItemId(RecommendationResult result) =>
        result is { Succeeded: true, Id: not null };

    private static RecommendationLibraryItemContent BuildContent(RecommendationLibraryEdit.EditModel model) =>
        new(
            model.Title,
            model.Body,
            string.IsNullOrWhiteSpace(model.DefaultPriority) ? null : model.DefaultPriority,
            model.Active);
}
