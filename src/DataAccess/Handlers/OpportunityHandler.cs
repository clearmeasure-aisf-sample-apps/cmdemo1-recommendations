using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.Opportunities;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>Reads opportunities (spec feature 5).</summary>
public class OpportunityHandler(DataContext context)
    : IRequestHandler<OpportunityByIdQuery, OpportunityDetail?>
{
    public async Task<OpportunityDetail?> Handle(
        OpportunityByIdQuery request,
        CancellationToken cancellationToken = default)
    {
        var stages = await OpportunityStageLookup.LoadAsync(context, cancellationToken);
        var row = await LoadRowAsync(request.OpportunityId, cancellationToken);
        return row is null ? null : MapDetail(row, stages);
    }

    private async Task<OpportunityRow?> LoadRowAsync(Guid id, CancellationToken cancellationToken)
    {
        return await (
                from deal in context.Set<Opportunity>().AsNoTracking()
                where deal.Id == id
                join account in context.Set<ClientAccount>().AsNoTracking()
                    on deal.ClientAccountId equals account.Id
                join owner in context.Set<Employee>().AsNoTracking()
                    on deal.OwnerId equals owner.Id
                join cmOwner in context.Set<Employee>().AsNoTracking()
                    on deal.AssignedCmProjectOwnerId equals cmOwner.Id into cmOwners
                from cmOwner in cmOwners.DefaultIfEmpty()
                select new OpportunityRow(deal, account, owner, cmOwner))
            .SingleOrDefaultAsync(cancellationToken);
    }

    private static OpportunityDetail MapDetail(
        OpportunityRow row,
        IReadOnlyDictionary<string, OpportunityStageLookup.StageRow> stages)
    {
        var stage = ResolveStage(row.Deal.StageItemKey, stages);
        return new OpportunityDetail(
            new OpportunityIdentity(row.Deal.Id, row.Deal.Name),
            new OpportunityStageInfo(row.Deal.StageItemKey, stage.Label, stage.IsClosedWon),
            new OpportunityAccountLink(row.Account.Id, row.Account.Name),
            new OpportunityDealFacts(
                row.Deal.ClosingDate,
                row.Deal.Amount,
                new OpportunityOwnershipInfo(row.Owner.DisplayName, row.CmOwner?.DisplayName),
                row.Deal.Description));
    }

    private static (string Label, bool IsClosedWon) ResolveStage(
        string itemKey,
        IReadOnlyDictionary<string, OpportunityStageLookup.StageRow> stages) =>
        stages.TryGetValue(itemKey, out var row)
            ? (row.Label, OpportunityStageRules.IsClosedWonStage(row.Semantics))
            : (itemKey, false);

    private sealed record OpportunityRow(
        Opportunity Deal,
        ClientAccount Account,
        Employee Owner,
        Employee? CmOwner);
}
