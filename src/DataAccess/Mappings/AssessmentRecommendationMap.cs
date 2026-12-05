using ClearMeasure.Bootcamp.Core.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClearMeasure.Bootcamp.DataAccess.Mappings;

/// <summary>Maps <see cref="AssessmentRecommendation"/> to <c>dbo.AssessmentRecommendation</c>.</summary>
public class AssessmentRecommendationMap : IEntityFrameworkMapping
{
    /// <inheritdoc />
    public void Map(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AssessmentRecommendation>(entity =>
        {
            entity.ToTable("AssessmentRecommendation", "dbo");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).IsRequired()
                .ValueGeneratedOnAdd()
                .HasDefaultValue(Guid.Empty);
            MapColumns(entity);
            ConfigureConventionOnly(entity);
            MapRelationships(entity);
        });
    }

    /// <summary>
    /// Ignores not-yet-wired lifecycle navigations and configures status conversion when
    /// <see cref="AssessmentRecommendation"/> is discovered via <see cref="Assessment.Recommendations"/>.
    /// </summary>
    internal static void ConfigureConventionOnly(EntityTypeBuilder<AssessmentRecommendation> entity)
    {
        entity.Ignore(e => e.Creator);
        entity.Ignore(e => e.Implementation);
        ConfigureStatusColumn(entity);
    }

    private static void ConfigureStatusColumn(EntityTypeBuilder<AssessmentRecommendation> entity)
    {
        entity.Property(e => e.Status)
            .HasConversion(new RecommendationStatusConverter())
            .HasMaxLength(3)
            .IsRequired();

        entity.Property(e => e.ImplementationProgress)
            .HasConversion(new ImplementationStatusConverter())
            .HasMaxLength(3)
            .IsRequired(false);
    }

    private static void MapColumns(EntityTypeBuilder<AssessmentRecommendation> entity)
    {
        entity.Property(e => e.Pillar).IsRequired().HasMaxLength(AssessmentRecommendation.PillarMaxLength);
        entity.Property(e => e.Title).IsRequired().HasMaxLength(AssessmentRecommendation.TitleMaxLength);
        entity.Property(e => e.Body).IsRequired(false).HasMaxLength(AssessmentRecommendation.BodyMaxLength);
        entity.Property(e => e.Current).IsRequired().HasDefaultValue(true);
        entity.Property(e => e.SupersededById).IsRequired(false);
        entity.Property(e => e.LastProgressedDate).IsRequired(false);
        ConfigureStatusColumn(entity);
    }

    private static void MapRelationships(EntityTypeBuilder<AssessmentRecommendation> entity)
    {
        // The assessment owns the recommendation; deleting the assessment removes its recommendations.
        entity.HasOne<Assessment>()
            .WithMany(a => a.Recommendations)
            .HasForeignKey(e => e.AssessmentId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        // The library item is optional provenance; deleting it keeps the derived recommendation.
        entity.HasOne<Recommendation>()
            .WithMany()
            .HasForeignKey(e => e.LibraryRecommendationId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        entity.HasIndex(e => e.AssessmentId).HasDatabaseName("IX_AssessmentRecommendation_AssessmentId");

        entity.HasOne(e => e.SupersededBy)
            .WithMany()
            .HasForeignKey(e => e.SupersededById)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
