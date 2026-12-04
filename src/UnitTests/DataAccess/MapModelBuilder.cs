using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess;

/// <summary>Builds an EF Core model containing a single mapping, for map unit tests.</summary>
public static class MapModelBuilder
{
    /// <summary>Returns the model produced by applying <paramref name="mapping"/> in an isolated SQLite context.</summary>
    public static IModel Build<TMapping>(TMapping mapping) where TMapping : IEntityFrameworkMapping
    {
        var options = new DbContextOptionsBuilder<SingleMapContext<TMapping>>().UseSqlite("DataSource=:memory:").Options;
        using var context = new SingleMapContext<TMapping>(options, mapping);
        return context.Model;
    }

    /// <summary>Returns the model produced by applying every <paramref name="mappings"/> entry in one shared SQLite context.</summary>
    public static IModel Build(IReadOnlyList<IEntityFrameworkMapping> mappings)
    {
        var options = new DbContextOptionsBuilder<MultiMapContext>().UseSqlite("DataSource=:memory:").Options;
        using var context = new MultiMapContext(options, mappings);
        return context.Model;
    }

    /// <summary>One context type per mapping so EF Core's model cache never mixes two mappings.</summary>
    private sealed class SingleMapContext<TMapping>(DbContextOptions options, TMapping mapping) : DbContext(options)
        where TMapping : IEntityFrameworkMapping
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder) => mapping.Map(modelBuilder);
    }

    /// <summary>Applies several mappings in one context for tests that need related entities together.</summary>
    private sealed class MultiMapContext(DbContextOptions options, IReadOnlyList<IEntityFrameworkMapping> mappings)
        : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var mapping in mappings)
                mapping.Map(modelBuilder);
        }
    }
}
