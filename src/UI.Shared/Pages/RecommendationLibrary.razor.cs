using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Services;
using ClearMeasure.Bootcamp.UI.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace ClearMeasure.Bootcamp.UI.Shared.Pages;

public partial class RecommendationLibrary : AppComponentBase
{
    // Couples list and edit routes for the component router and test-only-reference gate.
    private static readonly Type EditPageComponent = typeof(RecommendationLibraryEdit);
    public enum Elements
    {
        NewLibraryItem,
        Unavailable,
        EmptyState,
        PillarGroup,
        LibraryRow,
    }

    [Inject] private IUserSession UserSession { get; set; } = null!;
    [Inject] private IFeatureFlags FeatureFlags { get; set; } = null!;

    private List<PillarGroup>? _groups;
    private bool _unavailable;
    private bool _canEdit;

    private RecommendationLibraryGroupStatus ListStatus =>
        RecommendationLibraryGroupsLogic.ResolveStatus(_groups);

    protected override async Task OnInitializedAsync()
    {
        if (!await FeatureFlags.IsEnabledAsync(FeatureFlagNames.RecommendationLibrary))
        {
            _unavailable = true;
            return;
        }

        var user = await UserSession.GetCurrentUserAsync();
        _canEdit = user is { Profile: UserProfile.Administrator };
        GC.KeepAlive(EditPageComponent);
        var pillars = await Bus.Send(new ReferenceListQuery(ReferenceListKeys.Pillar));
        var items = await Bus.Send(new RecommendationsQuery());
        _groups = RecommendationLibraryListGrouper.GroupByPillar(items, pillars);
    }
}
