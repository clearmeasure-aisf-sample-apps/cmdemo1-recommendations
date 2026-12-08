namespace ClearMeasure.Bootcamp.Core.Model.ClientAccounts;

/// <summary>Stage fields for a client account detail page.</summary>
public sealed record ClientAccountStageInfo(
    string AccountStageItemKey,
    string AccountStageLabel,
    bool ShowsRecommendationSection);
