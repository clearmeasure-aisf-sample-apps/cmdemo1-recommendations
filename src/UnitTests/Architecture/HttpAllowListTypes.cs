using ClearMeasure.Bootcamp.Core;
using ClearMeasure.Bootcamp.LlmGateway;
using ClearMeasure.Bootcamp.UI.Client.HealthChecks;

namespace ClearMeasure.Bootcamp.UnitTests.Architecture;

/// <summary>
/// Master's HTTP single-API allow-list: every concrete <see cref="IRemotableRequest"/> /
/// <see cref="IRemotableEvent"/> payload type accepted over the single API (excluding the
/// <c>WebServiceMessage</c> envelope).
/// </summary>
internal static class HttpAllowListTypes
{
    internal static readonly IReadOnlyList<string> MasterNames =
    [
        "ActiveEmployeesForOwnerQuery",
        "AddLibraryRecommendationToAssessmentCommand",
        "ApplicationChatQuery",
        "AssessmentByIdQuery",
        "AssessmentRecommendationDashboardQuery",
        "AssessmentRecommendationsQuery",
        "AssessmentsByClientQuery",
        "AssignedToCancelledCommand",
        "AssignedToInProgressCommand",
        "BuildingRoomSummaryQuery",
        "ClientAccountByIdQuery",
        "ContractClientAccountsQuery",
        "CreateAssessmentCommand",
        "CreateDatedWorkOrdersCommand",
        "CreateRecommendationCommand",
        "CreateTeamCommand",
        "CreateVendorCommand",
        "DeleteRecommendationCommand",
        "DeleteSearchViewCommand",
        "DeploymentIdentityQuery",
        "DraftToAssignedCommand",
        "EmployeeByUserNameQuery",
        "EmployeeGetAllQuery",
        "EmployeeManagerChainQuery",
        "EmployeeWorkLoadQuery",
        "EmployeeWorkLoadSummaryQuery",
        "FeatureFlagsQuery",
        "HealthCheckRemotableRequest",
        "InProgressToAssignedCommand",
        "InProgressToCancelledCommand",
        "InProgressToCompleteCommand",
        "InProgressToWaitingOnVendorCommand",
        "NotificationsPanelQuery",
        "OpportunityByIdQuery",
        "RecentWorkOrdersQuery",
        "RecommendationsByClientQuery",
        "RecommendationsQuery",
        "ReferenceListQuery",
        "RemoveAttachmentCommand",
        "SaveDraftCommand",
        "SaveSearchViewCommand",
        "SavedSearchViewsQuery",
        "ServerHealthCheckQuery",
        "SetImplementationStatusCommand",
        "SlaHealthQuery",
        "StaleAssessmentRecommendationsQuery",
        "TeamsQuery",
        "UpdateClientSuccessManagerCommand",
        "UpdateRecommendationCommand",
        "UpdateReferenceListItemLabelCommand",
        "UserLoggedInEvent",
        "VendorsQuery",
        "WaitingOnVendorToCancelledCommand",
        "WaitingOnVendorToInProgressCommand",
        "WorkOrderAttachmentsQuery",
        "WorkOrderBuildingsQuery",
        "WorkOrderByNumberQuery",
        "WorkOrderCountByStatusQuery",
        "WorkOrderReportsQuery",
        "WorkOrderSearchSummaryQuery",
        "WorkOrderSpecificationQuery",
        "WorkOrderStatusHistoryQuery",
        "WorkOrdersByNumbersQuery"
    ];

    internal static IReadOnlyList<string> ConcreteRemotableTypeNames()
    {
        var assemblies = new[]
        {
            typeof(IRemotableRequest).Assembly,
            typeof(ServerHealthCheckQuery).Assembly,
            typeof(ChatClientConfigQuery).Assembly
        };

        return assemblies
            .SelectMany(assembly => assembly.GetTypes())
            .Where(IsConcreteRemotablePayload)
            .Select(type => type.Name)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();
    }

    private static bool IsConcreteRemotablePayload(Type type) =>
        type is { IsClass: true, IsAbstract: false }
        && (typeof(IRemotableRequest).IsAssignableFrom(type)
            || typeof(IRemotableEvent).IsAssignableFrom(type));
}
