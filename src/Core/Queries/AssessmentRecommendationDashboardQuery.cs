using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Lists assessment recommendations for the by-status dashboard, optionally filtered by
/// <see cref="LifecycleKey"/> and/or <see cref="ImplementationKey"/> (JSON keys; null matches all).
/// </summary>
[RequiresFeature(FeatureFlagNames.Recommendations)]
public sealed record AssessmentRecommendationDashboardQuery : IRequest<AssessmentRecommendation[]>, IRemotableRequest
{
    /// <summary>JSON key of the lifecycle status to match, or null for every lifecycle status.</summary>
    public string? LifecycleKey { get; init; }

    /// <summary>JSON key of the implementation status to match, or null for every implementation status.</summary>
    public string? ImplementationKey { get; init; }
}
