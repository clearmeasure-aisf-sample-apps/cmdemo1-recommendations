using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess;

[TestFixture]
public class RecommendationMapTests
{
    [Test]
    public void Map_Should_TargetRecommendationTableInDbo()
    {
        var entityType = MapModelBuilder.Build(new RecommendationMap()).FindEntityType(typeof(Recommendation))!;

        entityType.GetTableName().ShouldBe("Recommendation");
        entityType.GetSchema().ShouldBe("dbo");
    }

    [Test]
    public void Map_Should_ApplyMaxLengthsFromConstants()
    {
        var entityType = MapModelBuilder.Build(new RecommendationMap()).FindEntityType(typeof(Recommendation))!;

        entityType.FindProperty(nameof(Recommendation.Pillar))!.GetMaxLength().ShouldBe(Recommendation.PillarMaxLength);
        entityType.FindProperty(nameof(Recommendation.Title))!.GetMaxLength().ShouldBe(Recommendation.TitleMaxLength);
        entityType.FindProperty(nameof(Recommendation.Body))!.GetMaxLength().ShouldBe(Recommendation.BodyMaxLength);
    }

    [Test]
    public void Map_Should_CreatePillarIndex()
    {
        var entityType = MapModelBuilder.Build(new RecommendationMap()).FindEntityType(typeof(Recommendation))!;

        entityType.GetIndexes().Any(i => i.GetDatabaseName() == "IX_Recommendation_Pillar").ShouldBeTrue();
    }
}
