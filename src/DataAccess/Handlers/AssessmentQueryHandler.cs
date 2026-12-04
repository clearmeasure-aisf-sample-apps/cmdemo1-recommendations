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
        IRequestHandler<CreateAssessmentCommand, CreateAssessmentResult>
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

    /// <summary>Creates the assessment when shape validation passes. Otherwise returns a Failed result and writes nothing.</summary>
    public async Task<CreateAssessmentResult> Handle(CreateAssessmentCommand request,
        CancellationToken cancellationToken = default)
    {
        if (FailedResult(shapeRules.ErrorMessages(request)) is { } failure)
        {
            return failure;
        }

        var client = await context.Set<ClientAccount>()
            .SingleOrDefaultAsync(c => c.Id == request.ClientId, cancellationToken);
        if (client is null)
        {
            return new CreateAssessmentResult(false, $"No client account with id {request.ClientId}.", null);
        }

        var assessment = new Assessment
        {
            Client = client,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Status = request.Status,
            CreatedDate = time.GetUtcNow().UtcDateTime
        };
        context.Add(assessment);
        await context.SaveChangesAsync(cancellationToken);

        return new CreateAssessmentResult(true, "Assessment created.", assessment.Id);
    }

    private static CreateAssessmentResult? FailedResult(IReadOnlyList<string> violations) =>
        violations.Count > 0
            ? new CreateAssessmentResult(false, string.Join(" ", violations), null)
            : null;
}
