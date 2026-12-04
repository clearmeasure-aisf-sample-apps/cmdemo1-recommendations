using ClearMeasure.Bootcamp.DataAccess.Mappings;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.DataAccess.Mappings;

[TestFixture]
public class RecommendationMapTests
{
    [Test]
    public void Map_Should_BeAnEntityFrameworkMapping()
    {
        var map = new RecommendationMap();

        map.ShouldBeAssignableTo<IEntityFrameworkMapping>();
    }
}
