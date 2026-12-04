using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.StateCommands;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>
/// Loads an <see cref="AssessmentRecommendation"/> by id, applies the requested
/// <see cref="ImplementationStatus"/> (guarded to accepted recommendations by the domain model), and
/// saves through EF Core.
/// </summary>
public class SetImplementationStatusCommandHandler(DataContext dbContext)
    : IRequestHandler<SetImplementationStatusCommand, SetImplementationStatusCommandResult>
{
    /// <inheritdoc />
    public async Task<SetImplementationStatusCommandResult> Handle(
        SetImplementationStatusCommand request,
        CancellationToken cancellationToken)
    {
        var recommendation = await dbContext.Set<AssessmentRecommendation>()
            .SingleAsync(item => item.Id == request.Recommendation.Id, cancellationToken);

        recommendation.SetImplementationStatus(request.ImplementationStatus);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new SetImplementationStatusCommandResult(recommendation, request.ImplementationStatus);
    }
}
