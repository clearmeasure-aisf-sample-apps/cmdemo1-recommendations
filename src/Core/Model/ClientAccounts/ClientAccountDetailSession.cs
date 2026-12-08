using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Services;

namespace ClearMeasure.Bootcamp.Core.Model.ClientAccounts;

/// <summary>Loads and updates a client account detail page (S3).</summary>
public static class ClientAccountDetailSession
{
    /// <summary>Loads detail state when the feature is enabled.</summary>
    public static async Task<ClientAccountDetailPageState> LoadAsync(
        bool featureEnabled,
        IBus bus,
        Guid clientAccountId)
    {
        if (!featureEnabled)
        {
            return new ClientAccountDetailPageState(Unavailable: true, NotFound: false, Body: null);
        }

        var detail = await bus.Send(new ClientAccountByIdQuery(clientAccountId));
        if (detail is null)
        {
            return new ClientAccountDetailPageState(Unavailable: false, NotFound: true, Body: null);
        }

        var assessments = await bus.Send(new AssessmentsByClientQuery(clientAccountId));
        IReadOnlyList<RecommendationsByClient>? recommendations = detail.Stage.ShowsRecommendationSection
            ? await bus.Send(new RecommendationsByClientQuery(detail.Name))
            : null;

        return new ClientAccountDetailPageState(
            Unavailable: false,
            NotFound: false,
            Body: new ClientAccountDetailBody(detail, assessments, recommendations));
    }

    /// <summary>Persists a client success manager change.</summary>
    public static Task<UpdateClientSuccessManagerResult> SaveClientSuccessManagerAsync(
        IBus bus,
        Guid clientAccountId,
        Guid? clientSuccessManagerId) =>
        bus.Send(new UpdateClientSuccessManagerCommand(clientAccountId, clientSuccessManagerId));
}
