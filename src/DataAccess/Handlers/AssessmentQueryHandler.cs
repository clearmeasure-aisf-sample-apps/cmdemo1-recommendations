using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Validation;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>Reads and creates assessments.</summary>
public class AssessmentQueryHandler(DataContext context, TimeProvider time, CreateAssessmentCommandShapeRules shapeRules)
    : IRequestHandler<AssessmentsByClientQuery, Assessment[]>,
        IRequestHandler<AssessmentByIdQuery, Assessment?>,
        IRequestHandler<CreateAssessmentCommand, CreateAssessmentResult>,
        IRequestHandler<RecommendationsByClientQuery, IReadOnlyList<RecommendationsByClient>>
{
    /// <summary>Returns every assessment for the client, ordered by creation date descending.</summary>
    public async Task<Assessment[]> Handle(AssessmentsByClientQuery request,
        CancellationToken cancellationToken = default)
    {
        var items = await context.Set<Assessment>()
            .AsNoTracking()
            .Where(a => a.Client!.Id == request.ClientId)
            .Include(a => a.Client)
            .ToListAsync(cancellationToken);

        return items.OrderByDescending(a => a.CreatedDate).ToArray();
    }

    /// <summary>Returns a single assessment by id, or null when not found.</summary>
    public async Task<Assessment?> Handle(AssessmentByIdQuery request,
        CancellationToken cancellationToken = default)
    {
        return await context.Set<Assessment>()
            .AsNoTracking()
            .Include(a => a.Client)
            .SingleOrDefaultAsync(a => a.Id == request.Id, cancellationToken);
    }

    /// <summary>Returns assessment recommendations for one client account, newest first.</summary>
    public async Task<IReadOnlyList<RecommendationsByClient>> Handle(
        RecommendationsByClientQuery request,
        CancellationToken cancellationToken = default)
    {
        return await (
            from recommendation in context.Set<AssessmentRecommendation>().AsNoTracking()
            join assessment in context.Set<Assessment>() on recommendation.AssessmentId equals assessment.Id
            join client in context.Set<ClientAccount>()
                on EF.Property<Guid>(assessment, "ClientId") equals client.Id
            where client.Name == request.Client
            orderby recommendation.CreatedDate descending, recommendation.Title
            select new RecommendationsByClient(
                Client: client.Name,
                Title: recommendation.Title,
                Description: recommendation.Body,
                CreatedDate: recommendation.CreatedDate ?? DateTime.MinValue))
            .ToListAsync(cancellationToken);
    }

    /// <summary>Creates the assessment when shape validation passes and the client exists. Otherwise returns a Failed result and writes nothing.</summary>
    public async Task<CreateAssessmentResult> Handle(CreateAssessmentCommand request,
        CancellationToken cancellationToken = default)
    {
        var client = await context.Set<ClientAccount>()
            .SingleOrDefaultAsync(c => c.Id == request.ClientId, cancellationToken);

        if (PrepareCreate(request, client) is { } failure)
        {
            return failure;
        }

        var assessment = ApplyCreate(request, client!);
        await context.SaveChangesAsync(cancellationToken);

        return new CreateAssessmentResult(true, "Assessment created.", assessment.Id);
    }

    /// <summary>Builds and registers the assessment for the request; returns the entity with its new id.</summary>
    private Assessment ApplyCreate(CreateAssessmentCommand request, ClientAccount client)
    {
        var assessment = new Assessment
        {
            Client = client,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Status = request.Status,
            CreatedDate = time.GetUtcNow().UtcDateTime
        };
        context.Add(assessment);
        return assessment;
    }

    /// <summary>Returns a failure when shape validation fails or the client does not exist; null when creation may proceed.</summary>
    private CreateAssessmentResult? PrepareCreate(CreateAssessmentCommand request, ClientAccount? client) =>
        FailedResult(shapeRules.ErrorMessages(request)) ?? NoClientResult(client, request);

    /// <summary>Returns a failure when the client is null; null otherwise.</summary>
    private static CreateAssessmentResult? NoClientResult(ClientAccount? client, CreateAssessmentCommand request) =>
        client is null ? new CreateAssessmentResult(false, $"No client account with id {request.ClientId}.", null) : null;

    /// <summary>Returns a failure when there are validation violations; null otherwise.</summary>
    private static CreateAssessmentResult? FailedResult(IReadOnlyList<string> violations) =>
        violations.Count > 0
            ? new CreateAssessmentResult(false, string.Join(" ", violations), null)
            : null;
}
