using ClearMeasure.Bootcamp.Core;
using ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;
using Microsoft.AspNetCore.Components;

namespace ClearMeasure.Bootcamp.UI.Shared.Pages;

/// <summary>Applies library edit save results to navigation and status UI.</summary>
internal static class RecommendationLibraryEditSaveUi
{
    internal static async Task RunAsync(
        IBus bus,
        NavigationManager navigation,
        RecommendationLibraryEditSaveRequest request,
        Action<string?> setStatusMessage)
    {
        var outcome = await RecommendationLibraryEditSession.SaveWhenAllowedAsync(bus, request);
        if (outcome is null)
        {
            return;
        }

        setStatusMessage(outcome.Message);
        if (outcome.NavigateToCreatedItemId is not null)
        {
            navigation.NavigateTo($"recommendations/library/{outcome.NavigateToCreatedItemId}");
        }
    }
}
