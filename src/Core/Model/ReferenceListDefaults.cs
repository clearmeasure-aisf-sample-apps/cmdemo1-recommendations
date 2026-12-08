namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>Seed values for every reference list (spec feature 2). Also used to bootstrap SQLite tests.</summary>
public static class ReferenceListDefaults
{
    /// <summary>All default list rows in deterministic order.</summary>
    public static IReadOnlyList<ReferenceListItem> CreateSeedItems()
    {
        var items = new List<ReferenceListItem>();
        items.AddRange(PillarItems());
        items.AddRange(PriorityItems());
        items.AddRange(RecommendationStageItems());
        items.AddRange(AssessmentStatusItems());
        items.AddRange(AssessmentTypeItems());
        items.AddRange(ImplementationOwnerItems());
        items.AddRange(RecommendationHealthItems());
        items.AddRange(AccountStageItems());
        items.AddRange(OpportunityStageItems());
        return items;
    }

    private static IEnumerable<ReferenceListItem> PillarItems() =>
    [
        Row(ReferenceListKeys.Pillar, "P1", "Pillar 1", 1),
        Row(ReferenceListKeys.Pillar, "P2", "Pillar 2", 2),
        Row(ReferenceListKeys.Pillar, "P3", "Pillar 3", 3),
        Row(ReferenceListKeys.Pillar, "P4", "Pillar 4", 4),
        Row(ReferenceListKeys.Pillar, "P5", "Pillar 5", 5),
    ];

    private static IEnumerable<ReferenceListItem> PriorityItems() =>
    [
        Row(ReferenceListKeys.Priority, "High", "High", 1),
        Row(ReferenceListKeys.Priority, "Medium", "Medium", 2),
        Row(ReferenceListKeys.Priority, "Low", "Low", 3),
    ];

    private static IEnumerable<ReferenceListItem> RecommendationStageItems() =>
    [
        Row(ReferenceListKeys.RecommendationStage, "Draft", "Draft", 1),
        Row(ReferenceListKeys.RecommendationStage, "Recommended", "Recommended", 2),
        Row(ReferenceListKeys.RecommendationStage, "Accepted", "Accepted", 3),
        Row(ReferenceListKeys.RecommendationStage, "InProgress", "In Progress", 4),
        Row(ReferenceListKeys.RecommendationStage, "Blocked", "Blocked", 5),
        Row(ReferenceListKeys.RecommendationStage, "Completed", "Completed", 6),
        Row(ReferenceListKeys.RecommendationStage, "Rejected", "Rejected", 7),
        Row(ReferenceListKeys.RecommendationStage, "Abandoned", "Abandoned", 8),
    ];

    private static IEnumerable<ReferenceListItem> AssessmentStatusItems() =>
    [
        Row(ReferenceListKeys.AssessmentStatus, "Planned", "Planned", 1),
        Row(ReferenceListKeys.AssessmentStatus, "InProgress", "In Progress", 2),
        Row(ReferenceListKeys.AssessmentStatus, "Delivered", "Delivered", 3),
    ];

    private static IEnumerable<ReferenceListItem> AssessmentTypeItems() =>
    [
        Row(ReferenceListKeys.AssessmentType, "Initial", "Initial", 1),
        Row(ReferenceListKeys.AssessmentType, "Reassessment", "Reassessment", 2),
        Row(ReferenceListKeys.AssessmentType, "Other", "Other", 3),
    ];

    private static IEnumerable<ReferenceListItem> ImplementationOwnerItems() =>
    [
        Row(ReferenceListKeys.ImplementationOwner, "ClientInHouse", "Client In-House", 1),
        Row(ReferenceListKeys.ImplementationOwner, "ClearMeasure", "Clear Measure", 2),
    ];

    private static IEnumerable<ReferenceListItem> RecommendationHealthItems() =>
    [
        Row(ReferenceListKeys.RecommendationHealth, "Green", "Green", 1),
        Row(ReferenceListKeys.RecommendationHealth, "Amber", "Amber", 2),
        Row(ReferenceListKeys.RecommendationHealth, "Red", "Red", 3),
    ];

    private static IEnumerable<ReferenceListItem> AccountStageItems() =>
    [
        Row(ReferenceListKeys.AccountStage, "A20", "A20-Sales Pre-Qualified", 1),
        Row(ReferenceListKeys.AccountStage, "A30", "A30-Sales Qualified", 2),
        WithSemantics(
            Row(ReferenceListKeys.AccountStage, "A40", "A40-Client", 3),
            ReferenceListItemSemantics.ContractClientAccountStage),
        Row(ReferenceListKeys.AccountStage, "A50", "A50-Former Client", 4),
        Row(ReferenceListKeys.AccountStage, "A80", "A80-Partners", 5),
    ];

    private static IEnumerable<ReferenceListItem> OpportunityStageItems() =>
    [
        WithSemantics(
            Row(ReferenceListKeys.OpportunityStage, "ProposalPriceQuote", "Proposal/Price Quote", 1),
            ReferenceListItemSemantics.ImplementationOpportunityStage),
        Row(ReferenceListKeys.OpportunityStage, "NegotiationReview", "Negotiation/Review", 2),
        WithSemantics(
            Row(ReferenceListKeys.OpportunityStage, "ClosedWon", "Closed Won", 3),
            ReferenceListItemSemantics.ClosedWonOpportunityStage),
        WithSemantics(
            Row(ReferenceListKeys.OpportunityStage, "ClosedWonGreen", "Closed Won (Green)", 4),
            ReferenceListItemSemantics.ClosedWonOpportunityStage
            | ReferenceListItemSemantics.ClosedWonGreenOpportunityStage),
    ];

    private static ReferenceListItem Row(string listKey, string itemKey, string displayLabel, int sortOrder) =>
        new()
        {
            ListKey = listKey,
            ItemKey = itemKey,
            DisplayLabel = displayLabel,
            SortOrder = sortOrder,
        };

    private static ReferenceListItem WithSemantics(
        ReferenceListItem item,
        ReferenceListItemSemantics semantics)
    {
        item.Semantics = semantics;
        return item;
    }
}