using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.FieldRules;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Services;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>
/// Recommendation library reads and administrator writes (spec feature 3).
/// </summary>
public class RecommendationHandler(DataContext context, IUserSession userSession) :
    IRequestHandler<RecommendationsQuery, Recommendation[]>,
    IRequestHandler<CreateRecommendationCommand, RecommendationResult>,
    IRequestHandler<UpdateRecommendationCommand, RecommendationResult>,
    IRequestHandler<DeleteRecommendationCommand, RecommendationResult>
{
    public async Task<Recommendation[]> Handle(RecommendationsQuery request,
        CancellationToken cancellationToken = default)
    {
        var recommendations = await context.Set<Recommendation>().AsNoTracking().ToListAsync(cancellationToken);
        return FilterAndOrder(recommendations, request.Pillar);
    }

    public async Task<RecommendationResult> Handle(CreateRecommendationCommand request,
        CancellationToken cancellationToken = default)
    {
        var denied = RecommendationLibraryWriteAuthorization.TryGetDeniedResult(
            await userSession.GetCurrentUserAsync());
        if (denied is not null)
        {
            return denied;
        }

        var owner = await userSession.GetCurrentUserAsync();
        if (owner is null)
        {
            return RecommendationResult.Failure("Current user is required to create a library item.");
        }

        var existingIds = await LoadLibraryIds(excludingId: null, cancellationToken);
        if (ValidateForCreate(request, existingIds) is { } failure)
        {
            return RecommendationResult.Failure(failure);
        }

        var recommendation = CreateEntity(request, owner.Id);
        await context.SaveChangesAsync(cancellationToken);
        return RecommendationResult.Success(recommendation.Id, $"Library item '{recommendation.LibraryId}' created.");
    }

    public async Task<RecommendationResult> Handle(UpdateRecommendationCommand request,
        CancellationToken cancellationToken = default)
    {
        var denied = RecommendationLibraryWriteAuthorization.TryGetDeniedResult(
            await userSession.GetCurrentUserAsync());
        if (denied is not null)
        {
            return denied;
        }

        var recommendation = await context.Set<Recommendation>()
            .SingleOrDefaultAsync(r => r.Id == request.Id, cancellationToken);
        if (recommendation is null)
        {
            return RecommendationResult.Failure("Recommendation not found.");
        }

        if (ValidateForUpdate(request) is { } failure)
        {
            return RecommendationResult.Failure(failure);
        }

        ApplyUpdate(recommendation, request);
        await context.SaveChangesAsync(cancellationToken);
        return RecommendationResult.Success(request.Id, $"Library item '{recommendation.LibraryId}' updated.");
    }

    public Task<RecommendationResult> Handle(DeleteRecommendationCommand request,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(RecommendationResult.Failure(
            "Library items cannot be deleted; set the item inactive instead."));

    private static Recommendation[] FilterAndOrder(
        List<Recommendation> recommendations, string? pillar)
    {
        if (!string.IsNullOrWhiteSpace(pillar))
        {
            var trimmed = pillar.Trim();
            recommendations = recommendations
                .Where(r => r.Pillar.Equals(trimmed, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return recommendations
            .OrderBy(r => r.Pillar, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.LibraryId, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static string? ValidateForCreate(
        CreateRecommendationCommand request, IReadOnlyList<string> existingLibraryIds)
    {
        var shapeFailure = RecommendationShapeRule.ValidateForCreate(
            request.LibraryId,
            request.Pillar,
            request.Title,
            request.Body,
            request.DefaultPriority);
        return shapeFailure ?? ViolationsOrNull(request.FindRuleViolations(existingLibraryIds));
    }

    private static string? ValidateForUpdate(UpdateRecommendationCommand request) =>
        RecommendationShapeRule.ValidateForUpdate(request.Title, request.Body, request.DefaultPriority);

    private static string? ViolationsOrNull(IReadOnlyList<string> violations) =>
        violations.Count > 0 ? string.Join(" ", violations) : null;

    private Recommendation CreateEntity(CreateRecommendationCommand request, Guid recordOwnerId)
    {
        var recommendation = new Recommendation
        {
            LibraryId = request.LibraryId.Trim(),
            Pillar = request.Pillar.Trim(),
            Title = request.Title.Trim(),
            Body = request.Body,
            DefaultPriority = string.IsNullOrWhiteSpace(request.DefaultPriority)
                ? null
                : request.DefaultPriority.Trim(),
            Active = request.Active,
            RecordOwnerId = recordOwnerId,
        };
        context.Add(recommendation);
        return recommendation;
    }

    private static void ApplyUpdate(Recommendation recommendation, UpdateRecommendationCommand request)
    {
        recommendation.Title = request.Title.Trim();
        recommendation.Body = request.Body;
        recommendation.DefaultPriority = string.IsNullOrWhiteSpace(request.DefaultPriority)
            ? null
            : request.DefaultPriority.Trim();
        recommendation.Active = request.Active;
    }

    private async Task<IReadOnlyList<string>> LoadLibraryIds(
        Guid? excludingId, CancellationToken cancellationToken)
    {
        var rows = await context.Set<Recommendation>().AsNoTracking().ToListAsync(cancellationToken);
        return rows
            .Where(r => excludingId == null || r.Id != excludingId.Value)
            .Select(r => r.LibraryId)
            .ToArray();
    }
}