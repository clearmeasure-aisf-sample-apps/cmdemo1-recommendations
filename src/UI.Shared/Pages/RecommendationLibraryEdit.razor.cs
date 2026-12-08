using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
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
    private string? MessageText { get; set; }
    private List<Option> _pillarOptions = [];
    private List<Option> _priorityOptions = [];

    protected override async Task OnInitializedAsync()
    {
        if (!await FeatureFlags.IsEnabledAsync(FeatureFlagNames.RecommendationLibrary))
        {
            Navigation.NavigateTo("recommendations/library");
            return;
        }

        var user = await UserSession.GetCurrentUserAsync();
        _canEdit = user is { Profile: UserProfile.Administrator };
        await LoadReferenceOptionsAsync();
        _model = IsNew ? CreateNewModel() : await LoadExistingModelAsync();
    }

    private async Task LoadReferenceOptionsAsync()
    {
        _pillarOptions = (await Bus.Send(new ReferenceListQuery(ReferenceListKeys.Pillar)))
            .Select(row => new Option(row.ItemKey, row.DisplayLabel)).ToList();
        _priorityOptions = (await Bus.Send(new ReferenceListQuery(ReferenceListKeys.Priority)))
            .Select(row => new Option(row.ItemKey, row.DisplayLabel)).ToList();
    }

    private EditModel CreateNewModel() =>
        new() { Pillar = _pillarOptions.FirstOrDefault()?.Key ?? "P1", Active = true };

    private async Task<EditModel?> LoadExistingModelAsync()
    {
        var item = (await Bus.Send(new RecommendationsQuery())).FirstOrDefault(row => row.Id == ItemId);
        return item is null
            ? null
            : new EditModel
            {
                LibraryId = item.LibraryId,
                Pillar = item.Pillar,
                Title = item.Title,
                Body = item.Body,
                DefaultPriority = item.DefaultPriority ?? "",
                Active = item.Active,
            };
    }

    protected async Task SaveAsync()
    {
        if (_model is null || !_canEdit)
        {
            return;
        }

        var content = new RecommendationLibraryItemContent(
            _model.Title,
            _model.Body,
            string.IsNullOrWhiteSpace(_model.DefaultPriority) ? null : _model.DefaultPriority,
            _model.Active);
        RecommendationResult result = IsNew
            ? await Bus.Send(new CreateRecommendationCommand(_model.LibraryId, _model.Pillar, content))
            : await Bus.Send(new UpdateRecommendationCommand(ItemId!.Value, content));

        MessageText = result.Message;
        if (result.Succeeded && IsNew && result.Id.HasValue)
        {
            Navigation.NavigateTo($"recommendations/library/{result.Id}");
        }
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
