using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Handlers;

/// <summary>Shared reference-list reads for handlers.</summary>
internal static class ReferenceListItemsQuery
{
    internal static Task<List<ReferenceListItem>> LoadAsync(
        DataContext context,
        string listKey,
        CancellationToken cancellationToken) =>
        context.Set<ReferenceListItem>()
            .AsNoTracking()
            .Where(item => item.ListKey == listKey)
            .ToListAsync(cancellationToken);
}
