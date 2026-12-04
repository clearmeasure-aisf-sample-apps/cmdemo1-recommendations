using ClearMeasure.Bootcamp.Core.Model;
using Microsoft.EntityFrameworkCore;

namespace ClearMeasure.Bootcamp.DataAccess.Mappings;

/// <summary>
/// Maps <see cref="Recommendation"/> to <c>dbo.Recommendation</c>.
/// </summary>
public class RecommendationMap : IEntityFrameworkMapping
{
    /// <inheritdoc />
    public void Map(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Recommendation>(entity =>
        {
            entity.ToTable("Recommendation", "dbo");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Id).IsRequired()
                .ValueGeneratedOnAdd()
                .HasDefaultValue(Guid.Empty);

            entity.Property(r => r.Pillar).IsRequired().HasMaxLength(Recommendation.PillarMaxLength);
            entity.Property(r => r.Title).IsRequired().HasMaxLength(Recommendation.TitleMaxLength);
            entity.Property(r => r.Body).HasMaxLength(Recommendation.BodyMaxLength);
            entity.HasIndex(r => r.Pillar).HasDatabaseName("IX_Recommendation_Pillar");
        });
    }
}
