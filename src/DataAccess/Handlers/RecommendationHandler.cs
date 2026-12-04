using ClearMeasure.Bootcamp.Core.Model;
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
        if (!string.IsNullOrWhiteSpace(request.Pillar))
        {
            var pillar = request.Pillar.Trim().ToLowerInvariant();
            recommendations = recommendations
                .Where(r => r.Pillar.Trim().ToLowerInvariant() == pillar)
                .ToList();
        }
        return recommendations
            .OrderBy(r => r.Pillar, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.Title, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    /// <summary>
    /// Creates the recommendation when shape validation and
    /// <see cref="CreateRecommendationCommand.FindRuleViolations"/> pass. Otherwise returns a failed
    /// <see cref="RecommendationResult"/> and writes nothing.
    /// </summary>
    public async Task<RecommendationResult> Handle(CreateRecommendationCommand request,
        CancellationToken cancellationToken = default)
    {
        if (ShapeError(request.Pillar, request.Title, request.Body) is { } shapeFailure)
        {
            return RecommendationResult.Failure(shapeFailure);
        }

        var existing = await LoadPairs(excludingId: null, cancellationToken);
        var violations = request.FindRuleViolations(existing);
        if (violations.Count > 0)
        {
            return RecommendationResult.Failure(string.Join(" ", violations));
        }

        var recommendation = new Recommendation
        {
            Pillar = request.Pillar.Trim(),
            Title = request.Title.Trim(),
            Body = request.Body
        };
        context.Add(recommendation);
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
        if (ShapeError(request.Pillar, request.Title, request.Body) is { } shapeFailure)
        {
            return RecommendationResult.Failure(shapeFailure);
        }

        var recommendation = await context.Set<Recommendation>()
            .SingleOrDefaultAsync(r => r.Id == request.Id, cancellationToken);
        if (recommendation == null)
        {
            return RecommendationResult.Failure("Recommendation not found.");
        }

        var others = await LoadPairs(excludingId: request.Id, cancellationToken);
        var violations = request.FindRuleViolations(others);
        if (violations.Count > 0)
        {
            return RecommendationResult.Failure(string.Join(" ", violations));
        }

        recommendation.Pillar = request.Pillar.Trim();
        recommendation.Title = request.Title.Trim();
        recommendation.Body = request.Body;
        await context.SaveChangesAsync(cancellationToken);
        return RecommendationResult.Success(recommendation.Id, $"Recommendation '{recommendation.Title}' updated.");
    }

    /// <summary>Deletes the recommendation by id; fails with a message when it does not exist.</summary>
    public async Task<RecommendationResult> Handle(DeleteRecommendationCommand request,
        CancellationToken cancellationToken = default)
    {
        var recommendation = await context.Set<Recommendation>()
            .SingleOrDefaultAsync(r => r.Id == request.Id, cancellationToken);
        if (recommendation == null)
        {
            return RecommendationResult.Failure("Recommendation not found.");
        }

        context.Remove(recommendation);
        await context.SaveChangesAsync(cancellationToken);
        return RecommendationResult.Success(request.Id, "Recommendation deleted.");
    }

    private async Task<IReadOnlyList<(string Pillar, string Title)>> LoadPairs(
        Guid? excludingId, CancellationToken cancellationToken)
    {
        var rows = await context.Set<Recommendation>().AsNoTracking()
            .Where(r => excludingId == null || r.Id != excludingId.Value)
            .ToListAsync(cancellationToken);
        return rows.Select(r => (r.Pillar, r.Title)).ToArray();
    }

    private static string? ShapeError(string pillar, string title, string? body)
    {
        if (string.IsNullOrWhiteSpace(pillar) || pillar.Trim().Length > Recommendation.PillarMaxLength)
        {
            return PillarError(pillar);
        }

        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > Recommendation.TitleMaxLength)
        {
            return TitleError(title);
        }

        if (body is { Length: > Recommendation.BodyMaxLength })
        {
            return $"'Body' must be at most {Recommendation.BodyMaxLength} characters.";
        }

        return null;
    }

    private static string PillarError(string pillar) =>
        string.IsNullOrWhiteSpace(pillar)
            ? "'Pillar' must not be empty."
            : $"'Pillar' must be at most {Recommendation.PillarMaxLength} characters.";

    private static string TitleError(string title) =>
        string.IsNullOrWhiteSpace(title)
            ? "'Title' must not be empty."
            : $"'Title' must be at most {Recommendation.TitleMaxLength} characters.";
}
