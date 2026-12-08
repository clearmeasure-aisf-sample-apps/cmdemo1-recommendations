using ClearMeasure.Bootcamp.Core;
using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.UI.Shared.Services;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Services;
using Microsoft.AspNetCore.Components;

namespace ClearMeasure.Bootcamp.UI.Shared.Pages;

internal static class RecommendationLibraryEditLoad
{
    internal static async Task<bool> RedirectWhenFeatureDisabledAsync(
        IFeatureFlags featureFlags,
        NavigationManager navigation)
    {
        if (await featureFlags.IsEnabledAsync(FeatureFlagNames.RecommendationLibrary))
        {
            return false;
        }

        navigation.NavigateTo("recommendations/library");
        return true;
    }

    internal static bool CanEditLibrary(Employee? user) =>
        user is { Profile: UserProfile.Administrator };

    internal static async Task<(List<RecommendationLibraryEdit.Option> Pillars, List<RecommendationLibraryEdit.Option> Priorities)>
        LoadReferenceOptionsAsync(IBus bus)
    {
        var pillars = (await bus.Send(new ReferenceListQuery(ReferenceListKeys.Pillar)))
            .Select(row => new RecommendationLibraryEdit.Option(row.ItemKey, row.DisplayLabel)).ToList();
        var priorities = (await bus.Send(new ReferenceListQuery(ReferenceListKeys.Priority)))
            .Select(row => new RecommendationLibraryEdit.Option(row.ItemKey, row.DisplayLabel)).ToList();
        return (pillars, priorities);
    }

    internal static RecommendationLibraryEdit.EditModel CreateNewModel(
        IReadOnlyList<RecommendationLibraryEdit.Option> pillarOptions) =>
        new() { Pillar = pillarOptions.FirstOrDefault()?.Key ?? "P1", Active = true };

    internal static async Task<RecommendationLibraryEdit.EditModel?> LoadExistingModelAsync(IBus bus, Guid? itemId)
    {
        var item = (await bus.Send(new RecommendationsQuery())).FirstOrDefault(row => row.Id == itemId);
        return item is null
            ? null
            : new RecommendationLibraryEdit.EditModel
            {
                LibraryId = item.LibraryId,
                Pillar = item.Pillar,
                Title = item.Title,
                Body = item.Body,
                DefaultPriority = item.DefaultPriority ?? "",
                Active = item.Active,
            };
    }
}