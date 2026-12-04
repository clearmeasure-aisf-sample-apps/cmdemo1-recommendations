using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess;

[TestFixture]
public class AssessmentRecommendationMapTests
{
    private static IModel BuildModel() =>
        MapModelBuilder.Build(new IEntityFrameworkMapping[] { new AssessmentMap(), new RecommendationMap(), new AssessmentRecommendationMap() });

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
