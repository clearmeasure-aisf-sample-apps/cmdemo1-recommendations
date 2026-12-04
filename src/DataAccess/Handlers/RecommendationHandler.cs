using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.FieldRules;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>
/// Creates, reads, updates and deletes reusable recommendations grouped by pillar (#2). Shape rules run here;
/// stored-data rules live on the commands (<c>FindRuleViolations</c>). Handlers map violations to a failed
/// <see cref="RecommendationResult"/> — never an exception.
/// </summary>
public class RecommendationHandler(DataContext context) :
    IRequestHandler<RecommendationsQuery, Recommendation[]>,
    IRequestHandler<CreateRecommendationCommand, RecommendationResult>,
    IRequestHandler<UpdateRecommendationCommand, RecommendationResult>,
    IRequestHandler<DeleteRecommendationCommand, RecommendationResult>
{
    /// <summary>
    /// Returns recommendations ordered by pillar then title (each ignoring case). When a pillar is given,
    /// only that pillar's rows are returned, matching ignoring case. Sorting happens in memory so SQLite and
    /// SQL Server give the same order.
    /// </summary>
    public async Task<Recommendation[]> Handle(RecommendationsQuery request,
        CancellationToken cancellationToken = default)
    {
        var recommendations = await context.Set<Recommendation>().AsNoTracking().ToListAsync(cancellationToken);
        return FilterAndOrder(recommendations, request.Pillar);
    }

    /// <summary>
    /// Creates the recommendation when shape validation and
    /// <see cref="CreateRecommendationCommand.FindRuleViolations"/> pass. Otherwise returns a failed
    /// <see cref="RecommendationResult"/> and writes nothing.
    /// </summary>
    public async Task<RecommendationResult> Handle(CreateRecommendationCommand request,
        CancellationToken cancellationToken = default)
    {
        var existing = await LoadPairs(excludingId: null, cancellationToken);
        if (ValidateForCreate(request, existing) is { } failure)
        {
            return RecommendationResult.Failure(failure);
        }

        var recommendation = ApplyCreate(request);
        await context.SaveChangesAsync(cancellationToken);
        return RecommendationResult.Success(recommendation.Id, $"Recommendation '{recommendation.Title}' created.");
    }

    /// <summary>
    /// Updates the recommendation when it exists, shape validation passes and no other recommendation shares
    /// its (pillar, title) ignoring case. Otherwise returns a failed <see cref="RecommendationResult"/> and
    /// writes nothing.
    /// </summary>
    public async Task<RecommendationResult> Handle(UpdateRecommendationCommand request,
        CancellationToken cancellationToken = default)
    {
        var recommendation = await context.Set<Recommendation>()
            .SingleOrDefaultAsync(r => r.Id == request.Id, cancellationToken);
        var others = await LoadPairs(excludingId: request.Id, cancellationToken);
        if (PrepareUpdate(recommendation, request, others) is { } failure)
        {
            return RecommendationResult.Failure(failure);
        }

        ApplyUpdate(recommendation!, request);
        await context.SaveChangesAsync(cancellationToken);
        return RecommendationResult.Success(request.Id, $"Recommendation '{request.Title.Trim()}' updated.");
    }

    /// <summary>Deletes the recommendation by id; fails with a message when it does not exist.</summary>
    public async Task<RecommendationResult> Handle(DeleteRecommendationCommand request,
        CancellationToken cancellationToken = default)
    {
        var recommendation = await context.Set<Recommendation>()
            .SingleOrDefaultAsync(r => r.Id == request.Id, cancellationToken);
        if (recommendation is null)
        {
            return RecommendationResult.Failure("Recommendation not found.");
        }

        context.Remove(recommendation);
        await context.SaveChangesAsync(cancellationToken);
        return RecommendationResult.Success(request.Id, "Recommendation deleted.");
    }

    /// <summary>Filters rows by pillar (when given) and orders by pillar then title, ignoring case.</summary>
    private static Recommendation[] FilterAndOrder(
        List<Recommendation> recommendations, string? pillar)
    {
        if (!string.IsNullOrWhiteSpace(pillar))
        {
            var trimmed = pillar.Trim().ToLowerInvariant();
            recommendations = recommendations
                .Where(r => r.Pillar.Trim().ToLowerInvariant() == trimmed)
                .ToList();
        }

        return recommendations
            .OrderBy(r => r.Pillar, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.Title, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    /// <summary>
    /// Runs shape validation and stored-data rules for a create. Returns the failure message when either
    /// fails; <c>null</c> when the command may proceed.
    /// </summary>
    private static string? ValidateForCreate(
        CreateRecommendationCommand request, IReadOnlyList<(string Pillar, string Title)> existing)
    {
        var shapeFailure = RecommendationShapeRule.Validate(request.Pillar, request.Title, request.Body);
        return shapeFailure ?? ViolationsOrNull(request.FindRuleViolations(existing));
    }

    /// <summary>
    /// Returns "Recommendation not found." when the recommendation is missing; otherwise runs shape
    /// validation and stored-data rules via <see cref="ValidateForUpdate"/>.
    /// </summary>
    private static string? PrepareUpdate(
        Recommendation? recommendation, UpdateRecommendationCommand request,
        IReadOnlyList<(string Pillar, string Title)> others)
    {
        if (recommendation is null)
            return "Recommendation not found.";
        return ValidateForUpdate(request, others);
    }

    /// <summary>
    /// Runs shape validation and stored-data rules for an update. Returns the failure message when either
    /// fails; <c>null</c> when the command may proceed.
    /// </summary>
    private static string? ValidateForUpdate(
        UpdateRecommendationCommand request, IReadOnlyList<(string Pillar, string Title)> others)
    {
        var shapeFailure = RecommendationShapeRule.Validate(request.Pillar, request.Title, request.Body);
        return shapeFailure ?? ViolationsOrNull(request.FindRuleViolations(others));
    }

    /// <summary>Joins rule violations into one message; <c>null</c> when there are none.</summary>
    private static string? ViolationsOrNull(IReadOnlyList<string> violations) =>
        violations.Count > 0 ? string.Join(" ", violations) : null;

    /// <summary>Adds a new recommendation to the context with trimmed pillar and title; returns it.</summary>
    private Recommendation ApplyCreate(CreateRecommendationCommand request)
    {
        var recommendation = new Recommendation
        {
            Pillar = request.Pillar.Trim(),
            Title = request.Title.Trim(),
            Body = request.Body
        };
        context.Add(recommendation);
        return recommendation;
    }

    /// <summary>Copies the command's trimmed pillar, title and body onto the tracked recommendation.</summary>
    private static void ApplyUpdate(Recommendation recommendation, UpdateRecommendationCommand request)
    {
        recommendation.Pillar = request.Pillar.Trim();
        recommendation.Title = request.Title.Trim();
        recommendation.Body = request.Body;
    }

    /// <summary>Loads all (pillar, title) pairs, optionally excluding one id, for stored-data rule checks.</summary>
    private async Task<IReadOnlyList<(string Pillar, string Title)>> LoadPairs(
        Guid? excludingId, CancellationToken cancellationToken)
    {
        var rows = await context.Set<Recommendation>().AsNoTracking().ToListAsync(cancellationToken);
        return rows
            .Where(r => excludingId == null || r.Id != excludingId.Value)
            .Select(r => (r.Pillar, r.Title))
            .ToArray();
    }
}
