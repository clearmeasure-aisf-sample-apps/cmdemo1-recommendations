using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class AssessmentRecommendationSpecificationsTests
{
    private static readonly DateTime Now = new(2026, 6, 1, 12, 0, 0, DateTimeKind.Utc);

    [Test]
    public void ShouldBeStale_WhenRecommendedAndOlderThanThreshold()
    {
        var recommendation = new AssessmentRecommendation
        {
            Pillar = "Delivery",
            Title = "Test",
            Status = RecommendationStatus.Recommended,
            CreatedDate = Now - AssessmentRecommendation.StaleThreshold - TimeSpan.FromDays(1)
        };

        AssessmentRecommendationSpecifications.IsStale(recommendation, Now).ShouldBeTrue();
    }

    [Test]
    public void ShouldNotBeStale_WhenRejected()
    {
        var recommendation = new AssessmentRecommendation
        {
            Pillar = "Delivery",
            Title = "Test",
            Status = RecommendationStatus.Rejected,
            CreatedDate = Now - TimeSpan.FromDays(90)
        };

        AssessmentRecommendationSpecifications.IsStale(recommendation, Now).ShouldBeFalse();
    }

    [Test]
    public void ShouldUseLastProgressedDate_WhenPresent()
    {
        var recommendation = new AssessmentRecommendation
        {
            Pillar = "Delivery",
            Title = "Test",
            Status = RecommendationStatus.Accepted,
            CreatedDate = Now - TimeSpan.FromDays(90),
            LastProgressedDate = Now - TimeSpan.FromDays(1)
        };

        AssessmentRecommendationSpecifications.IsStale(recommendation, Now).ShouldBeFalse();
    }
}
