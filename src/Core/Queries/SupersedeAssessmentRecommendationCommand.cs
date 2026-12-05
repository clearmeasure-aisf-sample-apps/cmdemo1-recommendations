using ClearMeasure.Bootcamp.Core.Model;
using MediatR;

namespace ClearMeasure.Bootcamp.Core.Queries;

/// <summary>
/// Records reassessment supersession: the prior recommendation is marked not current and points at the
/// replacement. Both rows must already exist.
/// </summary>
public sealed record SupersedeAssessmentRecommendationCommand(
    Guid PriorRecommendationId,
    Guid ReplacementRecommendationId) : IRequest<Unit>;