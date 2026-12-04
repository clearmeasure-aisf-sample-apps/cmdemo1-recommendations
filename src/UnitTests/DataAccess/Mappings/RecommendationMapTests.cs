using ClearMeasure.Bootcamp.Core.Model;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess.Mappings;

[TestFixture]
public class RecommendationMapTests
{
    private sealed class TestContext(DbContextOptions options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            new RecommendationMap().Map(modelBuilder);
        }
    }

    private static ModelBuilder BuildModel()
    {
        var options = new DbContextOptionsBuilder<TestContext>().UseInMemoryDatabase("rec-map-test").Options;
        using var context = new TestContext(options);
        return context.ModelBuilder;
    }

    [Test]
    public void Map_Should_TargetRecommendationTableInDbo()
    {
        var modelBuilder = BuildModel();

        var entityType = modelBuilder.Model.FindEntityType(typeof(Recommendation))!;

        entityType.GetTableName().ShouldBe("Recommendation");
        entityType.GetSchema().ShouldBe("dbo");
    }

    [Test]
    public void Map_Should_ApplyMaxLengthsFromConstants()
    {
        var entityType = BuildModel().Model.FindEntityType(typeof(Recommendation))!;

        entityType.FindProperty(nameof(Recommendation.Pillar))!.GetMaxLength().ShouldBe(Recommendation.PillarMaxLength);
        entityType.FindProperty(nameof(Recommendation.Title))!.GetMaxLength().ShouldBe(Recommendation.TitleMaxLength);
        entityType.FindProperty(nameof(Recommendation.Body))!.GetMaxLength().ShouldBe(Recommendation.BodyMaxLength);
    }

    [Test]
    public void Map_Should_CreatePillarIndex()
    {
        var entityType = BuildModel().Model.FindEntityType(typeof(Recommendation))!;

        entityType.GetIndexes().Any(i => i.GetDatabaseName() == "IX_Recommendation_Pillar").ShouldBeTrue();
    }
}
