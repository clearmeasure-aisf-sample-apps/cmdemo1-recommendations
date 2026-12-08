using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.FieldRules;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Services;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>Shared persistence helpers for recommendation library mutations.</summary>
internal static class RecommendationLibraryWrites
{
    internal static Task<RecommendationResult> CreateAsync(
        DataContext context,
        IUserSession userSession,
        CreateRecommendationCommand request,
        CancellationToken cancellationToken) =>
        CreateCoreAsync(context, userSession, request, cancellationToken);

    internal static Task<RecommendationResult> UpdateAsync(
        DataContext context,
        IUserSession userSession,
        UpdateRecommendationCommand request,
        CancellationToken cancellationToken) =>
        UpdateCoreAsync(context, userSession, request, cancellationToken);

    private static async Task<IReadOnlyList<string>> LoadLibraryIds(
        DataContext context, CancellationToken cancellationToken) =>
        await context.Set<Recommendation>().AsNoTracking()
            .Select(row => row.LibraryId)
            .ToListAsync(cancellationToken);

    private static string? ValidateCreate(CreateRecommendationCommand request, IReadOnlyList<string> existingIds)
    {
        var shapeFailure = RecommendationShapeRule.ValidateForCreate(
            request.LibraryId,
            request.Pillar,
            request.Content);
        return shapeFailure ?? ViolationsOrNull(request.FindRuleViolations(existingIds));
    }

    private static Recommendation AddEntity(DataContext context, CreateRecommendationCommand request, Guid ownerId)
    {
        var content = request.Content;
        var recommendation = new Recommendation
        {
            LibraryId = request.LibraryId.Trim(),
            Pillar = request.Pillar.Trim(),
            Title = content.Title.Trim(),
            Body = content.Body,
            DefaultPriority = TrimOrNull(content.DefaultPriority),
            Active = content.Active,
            RecordOwnerId = ownerId,
        };
        context.Add(recommendation);
        return recommendation;
    }

    private static void ApplyUpdate(Recommendation recommendation, UpdateRecommendationCommand request)
    {
        var content = request.Content;
        recommendation.Title = content.Title.Trim();
        recommendation.Body = content.Body;
        recommendation.DefaultPriority = TrimOrNull(content.DefaultPriority);
        recommendation.Active = content.Active;
    }

    private static async Task<RecommendationResult> CreateCoreAsync(
        DataContext context,
        IUserSession userSession,
        CreateRecommendationCommand request,
        CancellationToken cancellationToken)
    {
        var preflight = await PreflightCreateAsync(context, userSession, request, cancellationToken);
        if (preflight is not null)
        {
            return preflight;
        }

        var owner = (await userSession.GetCurrentUserAsync())!;
        var recommendation = AddEntity(context, request, owner.Id);
        await context.SaveChangesAsync(cancellationToken);
        return RecommendationResult.Success(recommendation.Id, $"Library item '{recommendation.LibraryId}' created.");
    }

    private static async Task<RecommendationResult?> PreflightCreateAsync(
        DataContext context,
        IUserSession userSession,
        CreateRecommendationCommand request,
        CancellationToken cancellationToken)
    {
        var denied = await DeniedForUserAsync(userSession);
        if (denied is not null)
        {
            return denied;
        }

        return await MissingUserResultAsync(userSession)
            ?? await CreateValidationFailureAsync(context, request, cancellationToken);
    }

    private static async Task<RecommendationResult> UpdateCoreAsync(
        DataContext context,
        IUserSession userSession,
        UpdateRecommendationCommand request,
        CancellationToken cancellationToken)
    {
        var denied = await DeniedForUserAsync(userSession);
        if (denied is not null)
        {
            return denied;
        }

        return await ApplyUpdateAsync(context, request, cancellationToken);
    }

    private static async Task<RecommendationResult?> MissingUserResultAsync(IUserSession userSession) =>
        await userSession.GetCurrentUserAsync() is null
            ? RecommendationResult.Failure(RecommendationLibraryMessages.CurrentUserMissing)
            : null;

    private static async Task<RecommendationResult?> CreateValidationFailureAsync(
        DataContext context,
        CreateRecommendationCommand request,
        CancellationToken cancellationToken)
    {
        var existingIds = await LoadLibraryIds(context, cancellationToken);
        var failure = ValidateCreate(request, existingIds);
        return failure is null ? null : RecommendationResult.Failure(failure);
    }

    private static async Task<RecommendationResult> ApplyUpdateAsync(
        DataContext context,
        UpdateRecommendationCommand request,
        CancellationToken cancellationToken)
    {
        var recommendation = await context.Set<Recommendation>()
            .SingleOrDefaultAsync(row => row.Id == request.Id, cancellationToken);
        if (recommendation is null)
        {
            return RecommendationResult.Failure("Recommendation not found.");
        }

        var shapeFailure = RecommendationShapeRule.ValidateForUpdate(request.Content);
        if (shapeFailure is not null)
        {
            return RecommendationResult.Failure(shapeFailure);
        }

        ApplyUpdate(recommendation, request);
        await context.SaveChangesAsync(cancellationToken);
        return RecommendationResult.Success(request.Id, $"Library item '{recommendation.LibraryId}' updated.");
    }

    private static async Task<RecommendationResult?> DeniedForUserAsync(IUserSession userSession) =>
        RecommendationLibraryWriteAuthorization.TryGetDeniedResult(await userSession.GetCurrentUserAsync());

    private static string? TrimOrNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? ViolationsOrNull(IReadOnlyList<string> violations) =>
        violations.Count > 0 ? string.Join(" ", violations) : null;
}
