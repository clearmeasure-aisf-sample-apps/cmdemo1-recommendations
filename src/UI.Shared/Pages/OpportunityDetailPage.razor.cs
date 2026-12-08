using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model.Opportunities;
using ClearMeasure.Bootcamp.UI.Shared.Services;
using Microsoft.AspNetCore.Components;
using OpportunityModel = ClearMeasure.Bootcamp.Core.Model.Opportunities.OpportunityDetail;

namespace ClearMeasure.Bootcamp.UI.Shared.Pages;

public partial class OpportunityDetailPage : AppComponentBase
{
    public enum Elements
    {
        Unavailable,
        NotFound,
        DealName,
        StageLabel,
        BasicsSection,
        AccountLink,
        AssessmentsSection,
        RecommendationsSection,
        ImplementationSection,
    }

    [Parameter] public Guid OpportunityId { get; set; }

    [Inject] private IFeatureFlags FeatureFlags { get; set; } = null!;

    private bool _unavailable;
    private bool _notFound;
    private OpportunityModel? _detail;

    protected override async Task OnInitializedAsync()
    {
        var enabled = await FeatureFlags.IsEnabledAsync(FeatureFlagNames.Assessments);
        var state = await OpportunityDetailSession.LoadAsync(enabled, Bus, OpportunityId);
        _unavailable = state.Unavailable;
        _notFound = state.NotFound;
        _detail = state.Detail;
    }
}
