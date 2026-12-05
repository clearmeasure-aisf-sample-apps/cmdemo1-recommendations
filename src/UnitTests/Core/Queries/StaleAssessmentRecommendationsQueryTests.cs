using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class StaleAssessmentRecommendationsQueryTests
{
    [Test]
    public void ShouldConstruct_WhenCreated()
    {
        var query = new StaleAssessmentRecommendationsQuery();

        query.ShouldNotBeNull();
    }
}
