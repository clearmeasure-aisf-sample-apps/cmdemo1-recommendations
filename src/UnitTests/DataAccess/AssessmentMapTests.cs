using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess;

[TestFixture]
public class AssessmentMapTests
{
    [Test]
    public void Map_Should_TargetAssessmentTableInDbo()
    {
        var entityType = MapModelBuilder.Build(new AssessmentMap()).FindEntityType(typeof(Assessment))!;

        entityType.GetTableName().ShouldBe("Assessment");
        entityType.GetSchema().ShouldBe("dbo");
    }

    [Test]
    public void Map_Should_ApplyMaxLengthsFromConstants()
    {
        var entityType = MapModelBuilder.Build(new AssessmentMap()).FindEntityType(typeof(Assessment))!;

        entityType.FindProperty(nameof(Assessment.Title))!.GetMaxLength().ShouldBe(Assessment.TitleMaxLength);
        entityType.FindProperty(nameof(Assessment.Description))!.GetMaxLength().ShouldBe(Assessment.DescriptionMaxLength);
    }

    [Test]
    public void Map_Should_CreateRequiredClientIdForeignKey()
    {
        var entityType = MapModelBuilder.Build(new AssessmentMap()).FindEntityType(typeof(Assessment))!;

        var foreignKey = entityType.GetForeignKeys().Single(fk => fk.Properties.Single().GetColumnName() == "ClientId");

        foreignKey.IsRequired.ShouldBeTrue();
    }
}
