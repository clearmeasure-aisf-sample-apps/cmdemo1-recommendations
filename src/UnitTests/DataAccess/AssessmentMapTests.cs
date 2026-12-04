using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess;

[TestFixture]
public class AssessmentMapTests
{
    private sealed class TestContext(DbContextOptions options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            new AssessmentMap().Map(modelBuilder);
        }
    }

    private static IModel BuildModel()
    {
        var options = new DbContextOptionsBuilder<TestContext>().UseSqlite("DataSource=:memory:").Options;
        using var context = new TestContext(options);
        return context.Model;
    }

    [Test]
    public void Map_Should_TargetAssessmentTableInDbo()
    {
        var entityType = BuildModel().FindEntityType(typeof(Assessment))!;

        entityType.GetTableName().ShouldBe("Assessment");
        entityType.GetSchema().ShouldBe("dbo");
    }

    [Test]
    public void Map_Should_ApplyMaxLengthsFromConstants()
    {
        var entityType = BuildModel().FindEntityType(typeof(Assessment))!;

        entityType.FindProperty(nameof(Assessment.Title))!.GetMaxLength().ShouldBe(Assessment.TitleMaxLength);
        entityType.FindProperty(nameof(Assessment.Description))!.GetMaxLength().ShouldBe(Assessment.DescriptionMaxLength);
    }

    [Test]
    public void Map_Should_CreateRequiredClientIdForeignKey()
    {
        var entityType = BuildModel().FindEntityType(typeof(Assessment))!;

        var foreignKey = entityType.GetForeignKeys().Single(fk => fk.Properties.Single().GetColumnName() == "ClientId");

        foreignKey.IsRequired.ShouldBeTrue();
    }
}
