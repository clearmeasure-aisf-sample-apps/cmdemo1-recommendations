using ClearMeasure.Bootcamp.Core.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClearMeasure.Bootcamp.DataAccess.Mappings;

public class OpportunityMap : IEntityFrameworkMapping
{
    public void Map(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Opportunity>(entity =>
        {
            entity.ToTable("Opportunity", "dbo");
            entity.HasKey(row => row.Id);
            entity.Property(row => row.Id).IsRequired().ValueGeneratedOnAdd();
            MapColumns(entity);
        });
    }

    private static void MapColumns(EntityTypeBuilder<Opportunity> entity)
    {
        entity.Property(row => row.Name).IsRequired().HasMaxLength(Opportunity.NameMaxLength);
        entity.Property(row => row.ClientAccountId).IsRequired();
        entity.Property(row => row.StageItemKey).IsRequired().HasMaxLength(ReferenceListItem.KeyMaxLength);
        entity.Property(row => row.ClosingDate).HasColumnType("date");
        entity.Property(row => row.Amount).HasColumnType("decimal(18,2)");
        entity.Property(row => row.OwnerId).IsRequired();
        entity.Property(row => row.AssignedCmProjectOwnerId).IsRequired(false);
        entity.Property(row => row.Description).IsRequired(false).HasMaxLength(Opportunity.DescriptionMaxLength);
        entity.Property(row => row.CreatedDate).HasColumnType("datetime2");
        entity.HasOne<ClientAccount>().WithMany().HasForeignKey(row => row.ClientAccountId);
        entity.HasOne<Employee>().WithMany().HasForeignKey(row => row.OwnerId);
        entity.HasOne<Employee>().WithMany().HasForeignKey(row => row.AssignedCmProjectOwnerId).IsRequired(false);
    }
}
