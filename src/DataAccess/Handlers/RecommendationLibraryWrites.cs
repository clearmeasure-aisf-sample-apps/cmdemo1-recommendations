using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.FieldRules;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>Shared persistence helpers for recommendation library mutations.</summary>
internal static class RecommendationLibraryWrites
{
    internal static async Task<IReadOnlyList<string>> LoadLibraryIds(
        DataContext context, CancellationToken cancellationToken) =>
        await context.Set<Recommendation>().AsNoTracking()
            .Select(row => row.LibraryId)
            .ToListAsync(cancellationToken);

    internal static string? ValidateCreate(CreateRecommendationCommand request, IReadOnlyList<string> existingIds)
    {
        var shapeFailure = RecommendationShapeRule.ValidateForCreate(
            request.LibraryId,
            request.Pillar,
            request.Content);
        return shapeFailure ?? ViolationsOrNull(request.FindRuleViolations(existingIds));
    }

    internal static Recommendation AddEntity(DataContext context, CreateRecommendationCommand request, Guid ownerId)
    {
        var content = request.Content;
        var recommendation = new Recommendation
        {
            LibraryId = request.LibraryId.Trim(),
            Pillar = request.Pillar.Trim(),
            Title = content.Title.Trim(),
            Body = content.Body,
            DefaultPriority = string.IsNullOrWhiteSpace(content.DefaultPriority)
                ? null
                : content.DefaultPriority.Trim(),
            Active = content.Active,
            RecordOwnerId = ownerId,
        };
        context.Add(recommendation);
        return recommendation;
    }

    internal static void ApplyUpdate(Recommendation recommendation, UpdateRecommendationCommand request)
    {
        var content = request.Content;
        recommendation.Title = content.Title.Trim();
        recommendation.Body = content.Body;
        recommendation.DefaultPriority = string.IsNullOrWhiteSpace(content.DefaultPriority)
            ? null
            : content.DefaultPriority.Trim();
        recommendation.Active = content.Active;
    }

    private static string? ViolationsOrNull(IReadOnlyList<string> violations) =>
        violations.Count > 0 ? string.Join(" ", violations) : null;
}
