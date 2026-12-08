using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.ClientAccounts;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.UI.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace ClearMeasure.Bootcamp.UI.Shared.Pages;

public partial class ContractClientDetail : AppComponentBase
{
    public enum Elements
    {
        Unavailable,
        NotFound,
        AccountName,
        AccountStage,
        CsmSection,
        CsmSelect,
        SaveCsm,
        SaveMessage,
        AssessmentsSection,
        AssessmentRow,
        RecommendationsSection,
        RecommendationRow,
    }

    [Parameter] public Guid ClientAccountId { get; set; }

    [Inject] private IFeatureFlags FeatureFlags { get; set; } = null!;

    private bool _unavailable;
    private bool _notFound;
    private ClientAccountDetailBody? _body;
    private Employee[]? _managerOptions;
    private Guid? _selectedManagerId;
    private string? _saveMessage;

    protected override async Task OnInitializedAsync()
    {
        var enabled = await FeatureFlags.IsEnabledAsync(FeatureFlagNames.Assessments);
        var state = await ClientAccountDetailSession.LoadAsync(enabled, Bus, ClientAccountId);
        _unavailable = state.Unavailable;
        _notFound = state.NotFound;
        _body = state.Body;
        _selectedManagerId = state.Body?.Detail.Csm.ClientSuccessManagerId;
        _managerOptions = enabled
            ? await Bus.Send(new ActiveEmployeesForOwnerQuery { Take = ActiveEmployeesForOwnerQuery.MaxTake })
            : null;
    }

    private string? GetSaveMessage() => _saveMessage;

    private async Task SaveCsmAsync()
    {
        if (_body is null)
        {
            return;
        }

        var result = await ClientAccountDetailSession.SaveClientSuccessManagerAsync(
            Bus,
            _body.Detail.Id,
            _selectedManagerId);
        _saveMessage = result.Message;
        if (result.Success)
        {
            _body = _body with
            {
                Detail = _body.Detail with
                {
                    Csm = _body.Detail.Csm with { ClientSuccessManagerId = _selectedManagerId },
                },
            };
        }
    }
}
