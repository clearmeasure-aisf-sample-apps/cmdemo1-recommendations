using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class RecommendationsByClientQueryTests
{
    [Test]
    public void ShouldCarryClientName_WhenConstructed()
    {
        var query = new RecommendationsByClientQuery("Acme Corp");

        query.Client.ShouldBe("Acme Corp");
    }
}
