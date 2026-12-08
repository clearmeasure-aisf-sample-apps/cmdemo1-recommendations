using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;

namespace ClearMeasure.Bootcamp.Core.Model.ClientAccounts;

/// <summary>Loaded body of S3 below gate/unavailable handling.</summary>
public sealed record ClientAccountDetailBody(
    ClientAccountDetail Detail,
    Assessment[] Assessments,
    IReadOnlyList<RecommendationsByClient>? Recommendations);
