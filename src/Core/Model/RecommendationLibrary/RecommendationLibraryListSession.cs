using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Services;

namespace ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;

/// <summary>Loads recommendation library list page state.</summary>
public static class RecommendationLibraryListSession
{
    /// <summary>Loads list state when the feature flag and user session are available.</summary>
    public static async Task<RecommendationLibraryListPageState> LoadAsync(
        bool featureEnabled,
        IUserSession userSession,
        IBus bus)
    {
        if (!featureEnabled)
        {
            return new RecommendationLibraryListPageState(Unavailable: true, CanEdit: false, Groups: null);
        }

        var user = await userSession.GetCurrentUserAsync();
        var canEdit = user is { Profile: UserProfile.Administrator };
        var pillars = await bus.Send(new ReferenceListQuery(ReferenceListKeys.Pillar));
        var items = await bus.Send(new RecommendationsQuery());
        var groups = RecommendationLibraryListGrouper.GroupByPillar(items, pillars);
        return new RecommendationLibraryListPageState(Unavailable: false, CanEdit: canEdit, Groups: groups);
    }
}
