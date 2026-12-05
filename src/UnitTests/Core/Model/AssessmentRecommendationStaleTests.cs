using ClearMeasure.Bootcamp.Core.Model;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class AssessmentRecommendationStaleTests
{
    private static readonly DateTime Now = new(2026, 6, 1, 12, 0, 0, DateTimeKind.Utc);

    [Test]
    public void ShouldRecordProgress_WhenStatusChanges()
    {
        var recommendation = new AssessmentRecommendation
        {
            Pillar = "Delivery",
            Title = "Test",
            Status = RecommendationStatus.Draft
        };

        recommendation.ChangeStatus(RecommendationStatus.Recommended);
        recommendation.RecordProgress(Now);

        recommendation.LastProgressedDate.ShouldBe(Now);
    }

    [Test]
    public void IsStale_ShouldBeFalse_WhenRecentlyProgressed()
    {
        var recommendation = new AssessmentRecommendation
        {
            Pillar = "Delivery",
            Title = "Test",
            Status = RecommendationStatus.Recommended,
            CreatedDate = Now,
            LastProgressedDate = Now
        };

        recommendation.IsStale(Now).ShouldBeFalse();
    }
}
