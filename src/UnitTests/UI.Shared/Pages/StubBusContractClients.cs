using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.ClientAccounts;
using ClearMeasure.Bootcamp.Core.Queries;
using MediatR;

namespace ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;

/// <summary>Stub bus for contract client Blazor tests.</summary>
public sealed class StubBusContractClients : StubBus
{
    public bool ContractClientStage { get; init; } = true;

    public ContractClientAccountListItem[] ListItems { get; init; } =
    [
        new(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Acme Client", "A40-Client", "Pat Manager"),
    ];

    public override Task<TResponse> Send<TResponse>(IRequest<TResponse> request) =>
        request switch
        {
            ContractClientAccountsQuery => Task.FromResult<TResponse>((TResponse)(object)ListItems),
            ClientAccountByIdQuery byId => FromDetail<TResponse>(ResolveDetail(byId.ClientAccountId)),
            UpdateClientSuccessManagerCommand => Task.FromResult<TResponse>(
                (TResponse)(object)new UpdateClientSuccessManagerResult(true, "saved")),
            ActiveEmployeesForOwnerQuery => Task.FromResult<TResponse>((TResponse)(object)SampleManagers()),
            AssessmentsByClientQuery => Task.FromResult<TResponse>((TResponse)(object)Array.Empty<Assessment>()),
            RecommendationsByClientQuery => Task.FromResult<TResponse>(
                (TResponse)(object)Array.Empty<RecommendationsByClient>()),
            _ => base.Send(request),
        };

    private static Employee[] SampleManagers() =>
    [
        new Employee
        {
            Id = Guid.NewGuid(),
            UserName = "mgr",
            FirstName = "Pat",
            LastName = "Manager",
            Active = true,
        },
    ];

    private static Task<TResponse> FromDetail<TResponse>(ClientAccountDetail? detail) =>
        detail is null
            ? Task.FromResult<TResponse>(default!)
            : Task.FromResult<TResponse>((TResponse)(object)detail);

    private ClientAccountDetail? ResolveDetail(Guid id) =>
        ListItems.FirstOrDefault(item => item.Id == id) is { } row
            ? new ClientAccountDetail(
                row.Id,
                row.Name,
                new ClientAccountStageInfo(ClientAccountContractStage.ContractClientItemKey, row.AccountStageLabel, ContractClientStage),
                new ClientAccountCsmInfo(null, row.ClientSuccessManagerDisplayName))
            : null;
}