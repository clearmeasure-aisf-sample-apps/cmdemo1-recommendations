using Asp.Versioning;
using ClearMeasure.Bootcamp.Core;
using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClearMeasure.Bootcamp.UI.Api.Controllers;

/// <summary>By-client dashboard: lists assessment recommendations for one client account.</summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/recommendations/by-client/{client}")]
[Route(ApiRoutes.VersionedApiPrefix + "/recommendations/by-client/{client}")]
[RequiresFeature(FeatureFlagNames.RecommendationsDashboard)]
public sealed class RecommendationsByClientController(IBus bus) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Get(string client) =>
        Ok(await bus.Send(new RecommendationsByClientQuery(client)));
}
