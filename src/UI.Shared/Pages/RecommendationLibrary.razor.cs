using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Services;
using ClearMeasure.Bootcamp.UI.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace ClearMeasure.Bootcamp.UI.Shared.Pages;

public partial class RecommendationLibrary : AppComponentBase
{
    public enum Elements
    {
        NewLibraryItem,
        Unavailable,
        EmptyState,
        PillarGroup,
        LibraryRow,
    }

    [Inject] public IUserSession UserSession { get; set; } = null!;
    [Inject] public IFeatureFlags FeatureFlags { get; set; } = null!;

    protected List<PillarGroup>? _groups;
    protected bool _unavailable;
    protected bool _canEdit;

    protected override async Task OnInitializedAsync()
    {
        if (!await FeatureFlags.IsEnabledAsync(FeatureFlagNames.RecommendationLibrary))
        {
            _unavailable = true;
            return;
        }

        var user = await UserSession.GetCurrentUserAsync();
        _canEdit = user is { Profile: UserProfile.Administrator };
        var pillars = (await Bus.Send(new ReferenceListQuery(ReferenceListKeys.Pillar)))
            .ToDictionary(row => row.ItemKey, row => row.DisplayLabel);
        var items = await Bus.Send(new RecommendationsQuery());
        _groups = items
            .GroupBy(item => item.Pillar, StringComparer.OrdinalIgnoreCase)
            .OrderBy(group => pillars.GetValueOrDefault(group.Key, group.Key), StringComparer.OrdinalIgnoreCase)
            .Select(group => new PillarGroup(
                group.Key,
                pillars.GetValueOrDefault(group.Key, group.Key),
                group.OrderBy(item => item.LibraryId, StringComparer.OrdinalIgnoreCase).ToArray()))
            .ToList();
    }

    protected sealed record PillarGroup(string PillarKey, string PillarLabel, Recommendation[] Items);
}
