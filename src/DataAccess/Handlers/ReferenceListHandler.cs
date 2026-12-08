using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.Core.Services;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>Reads and maintains configurable reference lists (spec feature 2).</summary>
public class ReferenceListHandler(DataContext context, IUserSession userSession)
    : IRequestHandler<ReferenceListQuery, ReferenceListItem[]>,
        IRequestHandler<UpdateReferenceListItemLabelCommand, UpdateReferenceListItemLabelResult>
{
    public async Task<ReferenceListItem[]> Handle(ReferenceListQuery request, CancellationToken cancellationToken = default)
    {
        var query = context.Set<ReferenceListItem>().AsNoTracking();
        if (!string.IsNullOrEmpty(request.ListKey))
        {
            query = query.Where(row => row.ListKey == request.ListKey);
        }

        return await query
            .OrderBy(row => row.ListKey)
            .ThenBy(row => row.SortOrder)
            .ThenBy(row => row.ItemKey)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<UpdateReferenceListItemLabelResult> Handle(
        UpdateReferenceListItemLabelCommand request,
        CancellationToken cancellationToken = default)
    {
        if (!request.TargetsRenamableList())
        {
            return new UpdateReferenceListItemLabelResult(false, "Only pillar labels can be renamed.");
        }

        var employee = await userSession.GetCurrentUserAsync();
        if (employee is null || employee.Profile != UserProfile.Administrator)
        {
            return new UpdateReferenceListItemLabelResult(false, "Only administrators can rename pillar labels.");
        }

        var row = await context.Set<ReferenceListItem>()
            .SingleOrDefaultAsync(
                item => item.ListKey == request.ListKey && item.ItemKey == request.ItemKey,
                cancellationToken);
        if (row is null)
        {
            return new UpdateReferenceListItemLabelResult(false, "Reference list item was not found.");
        }

        row.DisplayLabel = request.DisplayLabel.Trim();
        await context.SaveChangesAsync(cancellationToken);
        return new UpdateReferenceListItemLabelResult(true, "Pillar label updated.");
    }
}