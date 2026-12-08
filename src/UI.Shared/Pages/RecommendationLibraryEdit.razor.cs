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
    [Inject] public IUserSession UserSession { get; set; } = null!;
    [Inject] public NavigationManager Navigation { get; set; } = null!;
    [Inject] public IFeatureFlags FeatureFlags { get; set; } = null!;

    protected EditModel? _model;
    protected bool _canEdit;
    protected bool _isNew => !ItemId.HasValue;
    protected string? _message;
    protected List<Option> _pillarOptions = [];
    protected List<Option> _priorityOptions = [];

    protected override async Task OnInitializedAsync()
    {
        if (!await FeatureFlags.IsEnabledAsync(FeatureFlagNames.RecommendationLibrary))
        {
            Navigation.NavigateTo("recommendations/library");
            return;
        }

        var user = await UserSession.GetCurrentUserAsync();
        _canEdit = user is { Profile: UserProfile.Administrator };
        _pillarOptions = (await Bus.Send(new ReferenceListQuery(ReferenceListKeys.Pillar)))
            .Select(row => new Option(row.ItemKey, row.DisplayLabel)).ToList();
        _priorityOptions = (await Bus.Send(new ReferenceListQuery(ReferenceListKeys.Priority)))
            .Select(row => new Option(row.ItemKey, row.DisplayLabel)).ToList();

        if (_isNew)
        {
            _model = new EditModel { Pillar = _pillarOptions.FirstOrDefault()?.Key ?? "P1", Active = true };
            return;
        }

        var item = (await Bus.Send(new RecommendationsQuery())).FirstOrDefault(row => row.Id == ItemId);
        _model = item is null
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

        RecommendationResult result = _isNew
            ? await Bus.Send(new CreateRecommendationCommand(
                _model.LibraryId,
                _model.Pillar,
                _model.Title,
                _model.Body,
                string.IsNullOrWhiteSpace(_model.DefaultPriority) ? null : _model.DefaultPriority,
                _model.Active))
            : await Bus.Send(new UpdateRecommendationCommand(
                ItemId!.Value,
                _model.Title,
                _model.Body,
                string.IsNullOrWhiteSpace(_model.DefaultPriority) ? null : _model.DefaultPriority,
                _model.Active));

        _message = result.Message;
        if (result.Succeeded && _isNew && result.Id.HasValue)
        {
            Navigation.NavigateTo($"recommendations/library/{result.Id}");
        }
    }

    protected sealed class EditModel
    {
        public string LibraryId { get; set; } = "";
        public string Pillar { get; set; } = "";
        public string Title { get; set; } = "";
        public string? Body { get; set; }
        public string DefaultPriority { get; set; } = "";
        public bool Active { get; set; } = true;
    }

    protected sealed record Option(string Key, string Label);
}
