using System.Net.Mime;
using Asp.Versioning;
using ClearMeasure.Bootcamp.Core;
using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClearMeasure.Bootcamp.UI.Api.Controllers;

/// <summary>
/// By-client dashboard: lists assessment recommendations for one client account.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/recommendations/by-client/{client}")]
[Route(ApiRoutes.VersionedApiPrefix + "/recommendations/by-client/{client}")]
[RequiresFeature(FeatureFlagNames.RecommendationsDashboard)]
public sealed class RecommendationsByClientController(IBus bus) : ControllerBase
{
    /// <summary>
    /// Returns the recommendations for <paramref name="client"/>, newest first.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(IReadOnlyList<RecommendationsByClient>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(string client)
    {
        var recommendations = await bus.Send(new RecommendationsByClientQuery(client));
        return Ok(recommendations);
    }
}