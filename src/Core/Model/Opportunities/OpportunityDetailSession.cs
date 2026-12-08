using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Services;

namespace ClearMeasure.Bootcamp.Core.Model.Opportunities;

/// <summary>Loads opportunity panel state (S4).</summary>
public static class OpportunityDetailSession
{
    /// <summary>Loads detail when the assessments feature is enabled.</summary>
    public static async Task<OpportunityDetailPageState> LoadAsync(
        bool featureEnabled,
        IBus bus,
        Guid opportunityId)
    {
        if (!featureEnabled)
        {
            return new OpportunityDetailPageState(Unavailable: true, NotFound: false, Detail: null);
        }

        var detail = await bus.Send(new OpportunityByIdQuery(opportunityId));
        return detail is null
            ? new OpportunityDetailPageState(Unavailable: false, NotFound: true, Detail: null)
            : new OpportunityDetailPageState(Unavailable: false, NotFound: false, Detail: detail);
    }
}