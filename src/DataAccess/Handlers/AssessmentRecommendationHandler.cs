using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.StateCommands;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>
/// Attaches library recommendations to assessments (#4). Adding a library item creates an
/// <see cref="AssessmentRecommendation"/> derived from it, starting in Draft status. The handler validates
/// that the assessment exists and is open (not Closed) and that the library item exists; otherwise it
/// returns a failed result and writes nothing.
/// </summary>
public class AssessmentRecommendationHandler(DataContext context, TimeProvider timeProvider) :
    IRequestHandler<AddLibraryRecommendationToAssessmentCommand, AddLibraryRecommendationToAssessmentResult>,
    IRequestHandler<AssessmentRecommendationsQuery, AssessmentRecommendation[]>,
    IRequestHandler<AssessmentRecommendationDashboardQuery, AssessmentRecommendation[]>,
    IRequestHandler<SetImplementationStatusCommand, SetImplementationStatusCommandResult>,
    IRequestHandler<StaleAssessmentRecommendationsQuery, AssessmentRecommendation[]>,
    IRequestHandler<SupersedeAssessmentRecommendationCommand, Unit>
{
    /// <summary>
    /// Creates an assessment recommendation derived from the library item when the assessment exists and is
    /// open and the library item exists. Otherwise returns a failed result and writes nothing.
    /// </summary>
    public async Task<AddLibraryRecommendationToAssessmentResult> Handle(
        AddLibraryRecommendationToAssessmentCommand request, CancellationToken cancellationToken = default)
    {
        var assessment = await LoadAssessment(request.AssessmentId, cancellationToken);
        var library = await LoadLibraryItem(request.LibraryRecommendationId, cancellationToken);
        if (PrepareAdd(assessment, library) is { } failure)
        {
            return AddLibraryRecommendationToAssessmentResult.Failure(failure);
        }

        ApplyAdd(assessment!, library!);
        await context.SaveChangesAsync(cancellationToken);
        return AddLibraryRecommendationToAssessmentResult.Success(
            assessment!.Recommendations[^1].Id, "Recommendation added to the assessment.");
    }

    /// <summary>
    /// Loads an <see cref="AssessmentRecommendation"/> by id, applies the requested
    /// <see cref="ImplementationStatus"/> (accepted recommendations only, enforced by the domain model), and saves.
    /// </summary>
    public async Task<SetImplementationStatusCommandResult> Handle(
        SetImplementationStatusCommand request,
        CancellationToken cancellationToken = default)
    {
        var recommendation = await context.Set<AssessmentRecommendation>()
            .SingleAsync(item => item.Id == request.Recommendation.Id, cancellationToken);

        var command = request with { Recommendation = recommendation };
        command.Execute();
        recommendation.RecordProgress(timeProvider.GetUtcNow().UtcDateTime);
        await context.SaveChangesAsync(cancellationToken);

        return new SetImplementationStatusCommandResult(recommendation, request.ImplementationStatus);
    }

    /// <summary>Links an existing replacement to a prior assessment recommendation via <see cref="AssessmentRecommendation.SupersedeBy"/>.</summary>
    public async Task<Unit> Handle(
        SupersedeAssessmentRecommendationCommand request,
        CancellationToken cancellationToken = default)
    {
        var prior = await context.Set<AssessmentRecommendation>()
            .SingleAsync(r => r.Id == request.PriorRecommendationId, cancellationToken);
        var replacement = await context.Set<AssessmentRecommendation>()
            .SingleAsync(r => r.Id == request.ReplacementRecommendationId, cancellationToken);

        if (prior.IsSuperseded)
        {
            throw new InvalidOperationException("The prior assessment recommendation is already superseded.");
        }

        prior.SupersedeBy(replacement);
        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    /// <summary>Returns current recommendations attached to the assessment, ordered by pillar then title.</summary>
    public async Task<AssessmentRecommendation[]> Handle(AssessmentRecommendationsQuery request,
        CancellationToken cancellationToken = default)
    {
        var items = await context.Set<AssessmentRecommendation>()
            .AsNoTracking()
            .Where(r => r.AssessmentId == request.AssessmentId && r.Current)
            .ToListAsync(cancellationToken);

        return Order(items);
    }

    /// <summary>Lists assessment recommendations for the by-status dashboard.</summary>
    public async Task<AssessmentRecommendation[]> Handle(
        AssessmentRecommendationDashboardQuery request,
        CancellationToken cancellationToken = default)
    {
        var query = AssessmentRecommendationDashboardFilters.Apply(
            context.Set<AssessmentRecommendation>().AsNoTracking(),
            request);

        return await query
            .OrderBy(recommendation => recommendation.Pillar)
            .ThenBy(recommendation => recommendation.Title)
            .ToArrayAsync(cancellationToken);
    }

    /// <summary>Returns stale assessment recommendations, oldest first.</summary>
    public async Task<AssessmentRecommendation[]> Handle(
        StaleAssessmentRecommendationsQuery request,
        CancellationToken cancellationToken = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var results = await context.Set<AssessmentRecommendation>()
            .AsNoTracking()
            .Where(AssessmentRecommendationSpecifications.Stale(now))
            .OrderBy(recommendation => recommendation.LastProgressedDate ?? recommendation.CreatedDate)
            .ThenBy(recommendation => recommendation.Title)
            .ToListAsync(cancellationToken);

        return results.ToArray();
    }

    /// <summary>Loads the assessment by id, or null when it does not exist.</summary>
    private Task<Assessment?> LoadAssessment(Guid assessmentId, CancellationToken cancellationToken) =>
        context.Set<Assessment>().AsNoTracking().Include(a => a.Recommendations)
            .SingleOrDefaultAsync(a => a.Id == assessmentId, cancellationToken);

    /// <summary>Loads the library recommendation by id, or null when it does not exist.</summary>
    private Task<Recommendation?> LoadLibraryItem(Guid libraryId, CancellationToken cancellationToken) =>
        context.Set<Recommendation>().AsNoTracking().SingleOrDefaultAsync(r => r.Id == libraryId, cancellationToken);

    /// <summary>
    /// Returns a failure message when the assessment is missing, closed, or the library item is
    /// missing; otherwise null.
    /// </summary>
    private static string? PrepareAdd(Assessment? assessment, Recommendation? library)
    {
        if (assessment is null) return "Assessment not found.";
        return ClosedOrLibrary(assessment, library);
    }

    /// <summary>Returns a failure message when the assessment is closed or the library item is missing; otherwise null.</summary>
    private static string? ClosedOrLibrary(Assessment assessment, Recommendation? library) =>
        assessment.Status == AssessmentStatus.Closed
            ? "The assessment is closed and cannot receive recommendations."
            : LibraryOrNull(library);

    /// <summary>Returns a failure message when the library item is missing; otherwise null.</summary>
    private static string? LibraryOrNull(Recommendation? library) =>
        library is null ? "Library recommendation not found." : null;

    /// <summary>Derives a new draft recommendation from the library item and attaches it to the assessment.</summary>
    private void ApplyAdd(Assessment assessment, Recommendation libraryItem)
    {
        var derived = AssessmentRecommendation.FromLibrary(libraryItem);
        derived.AssessmentId = assessment.Id;
        context.Add(derived);
        assessment.Recommendations.Add(derived);
    }

    /// <summary>Orders recommendations by pillar then title, ignoring case.</summary>
    private static AssessmentRecommendation[] Order(List<AssessmentRecommendation> items) =>
        items
            .OrderBy(r => r.Pillar, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.Title, StringComparer.OrdinalIgnoreCase)
            .ToArray();
}
