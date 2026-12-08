using ClearMeasure.Bootcamp.Core.Model;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess;

/// <summary>Bootstraps reference list rows when DbUp has not run (SQLite integration tests).</summary>
public static class ReferenceListSeed
{
    /// <summary>Inserts <see cref="ReferenceListDefaults"/> when the table is empty.</summary>
    public static void EnsureSeeded(DbContext context)
    {
        if (context.Set<ReferenceListItem>().Any())
        {
            return;
        }

        context.Set<ReferenceListItem>().AddRange(ReferenceListDefaults.CreateSeedItems());
        context.SaveChanges();
    }
}
