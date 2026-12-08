using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Services;

namespace ClearMeasure.Bootcamp.Core.Model.ClientAccounts;

/// <summary>Loads contract clients list page state (S2).</summary>
public static class ClientAccountsListSession
{
    /// <summary>Loads rows when the assessments feature is enabled.</summary>
    public static async Task<ClientAccountsListPageState> LoadAsync(bool featureEnabled, IBus bus)
    {
        if (!featureEnabled)
        {
            return new ClientAccountsListPageState(Unavailable: true, Items: null);
        }

        var items = await bus.Send(new ContractClientAccountsQuery());
        return new ClientAccountsListPageState(Unavailable: false, Items: items);
    }
}
