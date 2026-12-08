using ClearMeasure.Bootcamp.Core.FeatureFlags;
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

    private EditModel? _model;
    private bool _canEdit;
    private bool IsNew => !ItemId.HasValue;
    private string? _statusMessage;

    private string? StatusMessage => _statusMessage;
    private List<Option> _pillarOptions = [];
    private List<Option> _priorityOptions = [];

    protected override async Task OnInitializedAsync()
    {
        if (await RecommendationLibraryEditLoad.RedirectWhenFeatureDisabledAsync(FeatureFlags, Navigation))
        {
            return;
        }

        var user = await UserSession.GetCurrentUserAsync();
        _canEdit = RecommendationLibraryEditLoad.CanEditLibrary(user);
        (_pillarOptions, _priorityOptions) = await RecommendationLibraryEditLoad.LoadReferenceOptionsAsync(Bus);
        _model = IsNew
            ? RecommendationLibraryEditLoad.CreateNewModel(_pillarOptions)
            : await RecommendationLibraryEditLoad.LoadExistingModelAsync(Bus, ItemId);
    }

    protected async Task SaveAsync()
    {
        if (_model is null || !_canEdit)
        {
            return;
        }

        var result = await RecommendationLibraryEditSave.SaveAsync(Bus, _model, IsNew, ItemId);
        _statusMessage = result.Message;
        RecommendationLibraryEditSave.NavigateAfterSave(Navigation, result, IsNew);
    }

    public sealed class EditModel
    {
        public string LibraryId { get; set; } = "";
        public string Pillar { get; set; } = "";
        public string Title { get; set; } = "";
        public string? Body { get; set; }
        public string DefaultPriority { get; set; } = "";
        public bool Active { get; set; } = true;
    }

    public sealed record Option(string Key, string Label);
}