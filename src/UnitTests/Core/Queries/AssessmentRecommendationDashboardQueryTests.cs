using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class AssessmentRecommendationDashboardQueryTests
{
    [Test]
    public void ShouldCarryFilterKeys_WhenConstructed()
    {
        var query = new AssessmentRecommendationDashboardQuery
        {
            LifecycleKey = RecommendationStatus.Accepted.Key,
            ImplementationKey = ImplementationStatus.InProgress.Key
        };

        query.LifecycleKey.ShouldBe(RecommendationStatus.Accepted.Key);
        query.ImplementationKey.ShouldBe(ImplementationStatus.InProgress.Key);
    }
}
