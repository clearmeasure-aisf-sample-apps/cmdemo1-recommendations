using ClearMeasure.Bootcamp.Core.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClearMeasure.Bootcamp.DataAccess.Mappings;

public class ClientAccountMap : IEntityFrameworkMapping
{
    public void Map(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ClientAccount>(entity =>
        {
            entity.ToTable("ClientAccount", "dbo");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).IsRequired()
                .ValueGeneratedOnAdd()
                .HasDefaultValue(Guid.Empty);
            MapColumns(entity);
            entity.Ignore(e => e.Assessments);
        });
    }

    private static void MapColumns(EntityTypeBuilder<ClientAccount> entity)
    {
        entity.Property(e => e.Name).IsRequired().HasMaxLength(ClientAccount.NameMaxLength);
        entity.Property(e => e.EmailAddress).IsRequired(false).HasMaxLength(ClientAccount.EmailAddressMaxLength);
        entity.Property(e => e.CreatedDate).HasColumnType("datetime2");
        entity.Property(e => e.AccountStageItemKey).IsRequired().HasMaxLength(ReferenceListItem.KeyMaxLength);
        entity.Property(e => e.ClientSuccessManagerId).IsRequired(false);
        entity.HasOne<Employee>()
            .WithMany()
            .HasForeignKey(account => account.ClientSuccessManagerId)
            .IsRequired(false);
    }

}
