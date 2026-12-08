using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;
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

    private RecommendationLibraryItemEditModel? _model;
    private bool _canEdit;
    private bool IsNew => !ItemId.HasValue;
    private string? _statusMessage;
    private List<RecommendationLibraryOption> _pillarOptions = [];
    private List<RecommendationLibraryOption> _priorityOptions = [];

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
            .Select(row => new RecommendationLibraryOption(row.ItemKey, row.DisplayLabel)).ToList();
        _priorityOptions = (await Bus.Send(new ReferenceListQuery(ReferenceListKeys.Priority)))
            .Select(row => new RecommendationLibraryOption(row.ItemKey, row.DisplayLabel)).ToList();
        _model = IsNew
            ? RecommendationLibraryEditMapper.CreateNew(_pillarOptions)
            : RecommendationLibraryEditMapper.MapExisting(
                (await Bus.Send(new RecommendationsQuery())).FirstOrDefault(row => row.Id == ItemId));
    }

    protected async Task SaveAsync()
    {
        if (_model is null || !_canEdit)
        {
            return;
        }

        var content = RecommendationLibraryItemContentFactory.FromEditModel(_model);
        RecommendationResult result = IsNew
            ? await Bus.Send(new CreateRecommendationCommand(_model.LibraryId, _model.Pillar, content))
            : await Bus.Send(new UpdateRecommendationCommand(ItemId!.Value, content));

        _statusMessage = result.Message;
        if (RecommendationLibraryNavigationRules.ShouldNavigateToCreatedItem(result, IsNew))
        {
            Navigation.NavigateTo($"recommendations/library/{result.Id}");
        }
    }
}
