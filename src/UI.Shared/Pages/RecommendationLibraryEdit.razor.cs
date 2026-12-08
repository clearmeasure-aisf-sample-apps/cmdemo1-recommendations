using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;
using ClearMeasure.Bootcamp.Core.Services;
using ClearMeasure.Bootcamp.UI.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace ClearMeasure.Bootcamp.UI.Shared.Pages;

public partial class RecommendationLibraryEdit : AppComponentBase
{
    public enum Elements
    {
        ReadOnly,
        LibraryId,
        Pillar,
        Title,
        Body,
        Priority,
        Active,
        Message,
        Save,
    }

    [Parameter] public Guid? ItemId { get; set; }
    [Inject] private IUserSession UserSession { get; set; } = null!;
    [Inject] private NavigationManager Navigation { get; set; } = null!;
    [Inject] private IFeatureFlags FeatureFlags { get; set; } = null!;

    private RecommendationLibraryItemEditModel? _model;
    private bool _canEdit;
    private bool _featureDisabled;
    internal bool IsNew => !ItemId.HasValue;
    private string? _statusMessage;
    private string _pillarOptionsMarkup = "";
    private string _priorityOptionsMarkup = "";

    protected override async Task OnInitializedAsync()
    {
        var enabled = await FeatureFlags.IsEnabledAsync(FeatureFlagNames.RecommendationLibrary);
        var state = await RecommendationLibraryEditSession.LoadAsync(
            UserSession,
            Bus,
            new RecommendationLibraryEditLoadRequest(enabled, ItemId, IsNew));
        if (state is null)
        {
            _featureDisabled = true;
            return;
        }

        _canEdit = state.CanEdit;
        _model = state.Model;
        _pillarOptionsMarkup = RecommendationLibrarySelectOptionsMarkup.Build(state.PillarOptions);
        _priorityOptionsMarkup = RecommendationLibrarySelectOptionsMarkup.Build(
            state.PriorityOptions,
            includeEmptyOption: true);
    }

    protected override void OnAfterRender(bool firstRender)
    {
        if (firstRender && _featureDisabled)
        {
            Navigation.NavigateTo("recommendations/library");
        }
    }

    protected async Task SaveAsync()
    {
        if (_model is null || !_canEdit)
        {
            return;
        }

        var outcome = await RecommendationLibraryEditSession.SaveAsync(Bus, _model, IsNew, ItemId);
        _statusMessage = outcome.Message;
        if (outcome.NavigateToCreatedItemId is not null)
        {
            Navigation.NavigateTo($"recommendations/library/{outcome.NavigateToCreatedItemId}");
        }
    }
}
