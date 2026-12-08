namespace ClearMeasure.Bootcamp.Core.Model.ClientAccounts;

/// <summary>State for the client account detail page.</summary>
public sealed record ClientAccountDetailPageState(bool Unavailable, bool NotFound, ClientAccountDetailBody? Body);
