using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.ClientAccounts;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>Reads and updates client accounts (spec feature 4).</summary>
public class ClientAccountHandler(DataContext context)
    : IRequestHandler<ContractClientAccountsQuery, ContractClientAccountListItem[]>,
        IRequestHandler<ClientAccountByIdQuery, ClientAccountDetail?>,
        IRequestHandler<UpdateClientSuccessManagerCommand, UpdateClientSuccessManagerResult>
{
    public async Task<ContractClientAccountListItem[]> Handle(
        ContractClientAccountsQuery request,
        CancellationToken cancellationToken = default)
    {
        var stages = await ClientAccountStageLookup.LoadAsync(context, cancellationToken);
        if (stages.ContractClientStageKeys.Count == 0)
        {
            return [];
        }

        var accounts = await LoadAccountsInStagesAsync(stages.ContractClientStageKeys, cancellationToken);
        return accounts
            .Select(row => MapListItem(row, stages.LabelFor(row.AccountStageItemKey)))
            .OrderBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public async Task<ClientAccountDetail?> Handle(
        ClientAccountByIdQuery request,
        CancellationToken cancellationToken = default)
    {
        var stages = await ClientAccountStageLookup.LoadAsync(context, cancellationToken);
        var row = await FindAccountRowAsync(request.ClientAccountId, cancellationToken);
        return row is null ? null : MapDetail(row, stages);
    }

    public async Task<UpdateClientSuccessManagerResult> Handle(
        UpdateClientSuccessManagerCommand request,
        CancellationToken cancellationToken = default)
    {
        var account = await context.Set<ClientAccount>()
            .SingleOrDefaultAsync(row => row.Id == request.ClientAccountId, cancellationToken);
        if (account is null)
        {
            return new UpdateClientSuccessManagerResult(false, "Client account was not found.");
        }

        if (await ValidateManagerAsync(request.ClientSuccessManagerId, cancellationToken) is { } error)
        {
            return error;
        }

        account.ClientSuccessManagerId = request.ClientSuccessManagerId;
        await context.SaveChangesAsync(cancellationToken);
        return new UpdateClientSuccessManagerResult(true, "Client Success Manager saved.");
    }

    private async Task<UpdateClientSuccessManagerResult?> ValidateManagerAsync(
        Guid? managerId,
        CancellationToken cancellationToken)
    {
        if (managerId is null)
        {
            return null;
        }

        var employee = await context.Set<Employee>()
            .AsNoTracking()
            .SingleOrDefaultAsync(row => row.Id == managerId.Value, cancellationToken);
        if (employee is null)
        {
            return new UpdateClientSuccessManagerResult(false, "Selected user was not found.");
        }

        return employee.Active
            ? null
            : new UpdateClientSuccessManagerResult(false, "Client Success Manager must be an active user.");
    }

    private async Task<AccountRow[]> LoadAccountsInStagesAsync(
        HashSet<string> stageKeys,
        CancellationToken cancellationToken)
    {
        return await (
                from account in context.Set<ClientAccount>().AsNoTracking()
                where stageKeys.Contains(account.AccountStageItemKey)
                join manager in context.Set<Employee>().AsNoTracking()
                    on account.ClientSuccessManagerId equals manager.Id into managers
                from manager in managers.DefaultIfEmpty()
                orderby account.Name
                select new AccountRow(account.Id, account.Name, account.AccountStageItemKey, manager))
            .ToArrayAsync(cancellationToken);
    }

    private async Task<AccountRow?> FindAccountRowAsync(Guid id, CancellationToken cancellationToken)
    {
        return await (
                from account in context.Set<ClientAccount>().AsNoTracking()
                where account.Id == id
                join manager in context.Set<Employee>().AsNoTracking()
                    on account.ClientSuccessManagerId equals manager.Id into managers
                from manager in managers.DefaultIfEmpty()
                select new AccountRow(account.Id, account.Name, account.AccountStageItemKey, manager))
            .SingleOrDefaultAsync(cancellationToken);
    }

    private static ContractClientAccountListItem MapListItem(AccountRow row, string stageLabel) =>
        new(row.Id, row.Name, stageLabel, row.Manager?.DisplayName);

    private static ClientAccountDetail MapDetail(AccountRow row, ClientAccountStageLookup.StageLookup stages)
    {
        var stageKey = row.AccountStageItemKey;
        return new ClientAccountDetail(
            row.Id,
            row.Name,
            new ClientAccountStageInfo(stageKey, stages.LabelFor(stageKey), stages.IsContractClient(stageKey)),
            new ClientAccountCsmInfo(row.Manager?.Id, row.Manager?.DisplayName));
    }

    private sealed record AccountRow(Guid Id, string Name, string AccountStageItemKey, Employee? Manager);
}
