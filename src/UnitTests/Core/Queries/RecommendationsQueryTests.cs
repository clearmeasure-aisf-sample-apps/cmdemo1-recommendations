using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class RecommendationsQueryTests
{
    [Test]
    public void Ctor_Should_DefaultPillarToNull()
    {
        var query = new RecommendationsQuery();

        query.Pillar.ShouldBeNull();
    }

    [Test]
    public void Ctor_Should_StorePillar()
    {
        var query = new RecommendationsQuery("Delivery");

        query.Pillar.ShouldBe("Delivery");
    }

    [Test]
    public void Query_Should_BeRequestForRecommendationArray()
    {
        var query = new RecommendationsQuery();

        query.ShouldBeAssignableTo<MediatR.IRequest<Recommendation[]>>();
    }
}
