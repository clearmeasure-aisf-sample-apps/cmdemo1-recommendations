using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess;

[TestFixture]
public class AssessmentRecommendationMapTests
{
    private sealed class TestContext(DbContextOptions options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            new AssessmentMap().Map(modelBuilder);
            new RecommendationMap().Map(modelBuilder);
            new AssessmentRecommendationMap().Map(modelBuilder);
        }
    }

    private static IModel BuildModel()
    {
        var options = new DbContextOptionsBuilder<TestContext>().UseSqlite("DataSource=:memory:").Options;
        using var context = new TestContext(options);
        return context.Model;
    }

    [Test]
    public void Map_Should_TargetAssessmentRecommendationTableInDbo()
    {
        var entityType = BuildModel().FindEntityType(typeof(AssessmentRecommendation))!;

        entityType.GetTableName().ShouldBe("AssessmentRecommendation");
        entityType.GetSchema().ShouldBe("dbo");
    }

    [Test]
    public void Map_Should_ApplyMaxLengthsFromConstants()
    {
        var entityType = BuildModel().FindEntityType(typeof(AssessmentRecommendation))!;

        entityType.FindProperty(nameof(AssessmentRecommendation.Pillar))!.GetMaxLength()
            .ShouldBe(AssessmentRecommendation.PillarMaxLength);
        entityType.FindProperty(nameof(AssessmentRecommendation.Title))!.GetMaxLength()
            .ShouldBe(AssessmentRecommendation.TitleMaxLength);
        entityType.FindProperty(nameof(AssessmentRecommendation.Body))!.GetMaxLength()
            .ShouldBe(AssessmentRecommendation.BodyMaxLength);
    }

    [Test]
    public void Map_Should_ConvertStatusToByte()
    {
        var entityType = BuildModel().FindEntityType(typeof(AssessmentRecommendation))!;

        // The byte conversion stores the enum as an integer column; assert the store type is integral.
        var property = entityType.FindProperty(nameof(AssessmentRecommendation.Status))!;
        property.ClrType.ShouldBe(typeof(RecommendationStatus));
        property.GetColumnType().ShouldBe("INTEGER");
    }

    [Test]
    public void Map_Should_CreateAssessmentIdIndex()
    {
        var entityType = BuildModel().FindEntityType(typeof(AssessmentRecommendation))!;

        entityType.GetIndexes().Any(i => i.GetDatabaseName() == "IX_AssessmentRecommendation_AssessmentId").ShouldBeTrue();
    }
}
