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
        MapModelBuilder.Build([new AssessmentMap(), new RecommendationMap(), new AssessmentRecommendationMap()]);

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
    public void Map_Should_PersistStatusAsThreeCharacterCode()
    {
        var entityType = BuildModel().FindEntityType(typeof(AssessmentRecommendation))!;

        var property = entityType.FindProperty(nameof(AssessmentRecommendation.Status))!;
        property.ClrType.ShouldBe(typeof(RecommendationStatus));
        property.GetMaxLength().ShouldBe(3);
    }

    [Test]
    public void Map_Should_CreateAssessmentIdIndex()
    {
        var entityType = BuildModel().FindEntityType(typeof(AssessmentRecommendation))!;

        entityType.GetIndexes().Any(i => i.GetDatabaseName() == "IX_AssessmentRecommendation_AssessmentId").ShouldBeTrue();
    }

    [Test]
    public void ImplementationStatusConverter_ShouldRoundTripStatus()
    {
        var converter = new ImplementationStatusConverter();
        var model = ImplementationStatus.InProgress;
        var toProvider = converter.ConvertToProviderExpression.Compile();
        var fromProvider = converter.ConvertFromProviderExpression.Compile();
        fromProvider(toProvider(model)).ShouldBe(model);
    }
}
