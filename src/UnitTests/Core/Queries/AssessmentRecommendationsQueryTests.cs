using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class AssessmentRecommendationsQueryTests
{
    [Test]
    public void New_WhenConstructed_CarriesAssessmentId()
    {
        var assessmentId = Guid.NewGuid();

        var query = new AssessmentRecommendationsQuery(assessmentId);

        query.AssessmentId.ShouldBe(assessmentId);
    }
}
