using ClearMeasure.Bootcamp.Core.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClearMeasure.Bootcamp.DataAccess.Mappings;

public class AssessmentMap : IEntityFrameworkMapping
{
    public void Map(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Assessment>(entity =>
        {
            entity.ToTable("Assessment", "dbo");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).IsRequired()
                .ValueGeneratedOnAdd()
                .HasDefaultValue(Guid.Empty);
            MapColumns(entity);
            MapClient(entity);
            MapRecommendations(modelBuilder, entity);
        });
    }

    private static void MapRecommendations(ModelBuilder modelBuilder, EntityTypeBuilder<Assessment> entity)
    {
        entity.HasMany(e => e.Recommendations)
            .WithOne()
            .HasForeignKey(r => r.AssessmentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AssessmentRecommendation>(AssessmentRecommendationMap.ConfigureConventionOnly);
    }

    private static void MapColumns(EntityTypeBuilder<Assessment> entity)
    {
        entity.Property(e => e.Title).IsRequired().HasMaxLength(Assessment.TitleMaxLength);
        entity.Property(e => e.Description).IsRequired(false).HasMaxLength(Assessment.DescriptionMaxLength);
        entity.Property(e => e.Status).HasConversion<byte>().IsRequired();
        entity.Property(e => e.CreatedDate).HasColumnType("datetime2");
        entity.Property(e => e.UpdatedDate).IsRequired(false).HasColumnType("datetime2");
    }

    /// <summary>The owning client account, loaded with every assessment.</summary>
    private static void MapClient(EntityTypeBuilder<Assessment> entity)
    {
        entity.HasOne(e => e.Client)
            .WithMany(c => c.Assessments)
            .HasForeignKey("ClientId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        entity.Navigation(e => e.Client).AutoInclude();
    }
}
