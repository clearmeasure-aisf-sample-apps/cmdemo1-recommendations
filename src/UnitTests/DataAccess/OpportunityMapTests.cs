using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess;

[TestFixture]
public class OpportunityMapTests
{
    [Test]
    public void Map_Should_TargetOpportunityTableInDbo()
    {
        var entityType = MapModelBuilder.Build(new OpportunityMap()).FindEntityType(typeof(Opportunity))!;

        entityType.GetTableName().ShouldBe("Opportunity");
        entityType.GetSchema().ShouldBe("dbo");
    }
}