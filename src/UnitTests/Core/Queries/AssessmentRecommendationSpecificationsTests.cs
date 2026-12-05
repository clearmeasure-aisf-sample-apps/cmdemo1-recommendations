using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class AssessmentRecommendationSpecificationsTests
{
    private static readonly DateTime Now = new(2026, 6, 1, 12, 0, 0, DateTimeKind.Utc);

    [Test]
    public void IsStale_ShouldMatchEntityStaleLogic()
    {
        var recommendation = new AssessmentRecommendation
        {
            Pillar = "Delivery",
            Title = "Old",
            Status = RecommendationStatus.Recommended,
            CreatedDate = Now.AddDays(-40)
        };

        AssessmentRecommendationSpecifications.IsStale(recommendation, Now).ShouldBeTrue();
        recommendation.IsStale(Now).ShouldBeTrue();
    }
}
