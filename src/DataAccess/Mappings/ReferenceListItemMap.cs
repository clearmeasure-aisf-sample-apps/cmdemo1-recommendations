using ClearMeasure.Bootcamp.Core.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClearMeasure.Bootcamp.DataAccess.Mappings;

/// <summary>EF mapping for <see cref="ReferenceListItem"/>.</summary>
public class ReferenceListItemMap : IEntityFrameworkMapping
{
    public void Map(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReferenceListItem>(entity =>
        {
            entity.ToTable("ReferenceListItem", "dbo");
            entity.HasKey(row => new { row.ListKey, row.ItemKey });
            entity.Property(row => row.ListKey).IsRequired().HasMaxLength(ReferenceListItem.KeyMaxLength);
            entity.Property(row => row.ItemKey).IsRequired().HasMaxLength(ReferenceListItem.KeyMaxLength);
            entity.Property(row => row.DisplayLabel).IsRequired().HasMaxLength(ReferenceListItem.DisplayLabelMaxLength);
            entity.Property(row => row.SortOrder).IsRequired();
            entity.Property(row => row.Semantics).HasConversion<int>().IsRequired();
        });
    }
}