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
    internal bool IsNew => !ItemId.HasValue;
    private string? _statusMessage;
    private string _pillarOptionsMarkup = "";
    private string _priorityOptionsMarkup = "";

    protected override async Task OnInitializedAsync()
    {
        if (!await FeatureFlags.IsEnabledAsync(FeatureFlagNames.RecommendationLibrary))
        {
            Navigation.NavigateTo("recommendations/library");
            return;
        }

        var state = await RecommendationLibraryEditSession.LoadAsync(
            UserSession,
            Bus,
            new RecommendationLibraryEditLoadRequest(ItemId, IsNew));
        _canEdit = state.CanEdit;
        _model = state.Model;
        _pillarOptionsMarkup = RecommendationLibrarySelectOptionsMarkup.Build(state.PillarOptions);
        _priorityOptionsMarkup = RecommendationLibrarySelectOptionsMarkup.Build(
            state.PriorityOptions,
            includeEmptyOption: true);
    }

    protected Task SaveAsync() =>
        RecommendationLibraryEditSaveUi.RunAsync(
            Bus,
            Navigation,
            new RecommendationLibraryEditSaveRequest(_model, _canEdit, IsNew, ItemId),
            message => _statusMessage = message);
}
