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
    public void EffectiveLastProgressed_ShouldPreferLastProgressedDate()
    {
        var recommendation = new AssessmentRecommendation
        {
            Pillar = "Delivery",
            Title = "Test",
            CreatedDate = Now.AddDays(-10),
            LastProgressedDate = Now
        };

        recommendation.EffectiveLastProgressed.ShouldBe(Now);
    }

    [Test]
    public void EffectiveLastProgressed_ShouldFallBackToCreatedDate()
    {
        var created = Now.AddDays(-5);
        var recommendation = new AssessmentRecommendation
        {
            Pillar = "Delivery",
            Title = "Test",
            CreatedDate = created
        };

        recommendation.EffectiveLastProgressed.ShouldBe(created);
    }

    [Test]
    public void EffectiveLastProgressed_ShouldUseMinValue_WhenNoDates()
    {
        var recommendation = new AssessmentRecommendation { Pillar = "Delivery", Title = "Test" };

        recommendation.EffectiveLastProgressed.ShouldBe(DateTime.MinValue);
    }

    [Test]
    public void IsStale_ShouldBeTrue_WhenOpenCurrentAndPastThreshold()
    {
        var recommendation = new AssessmentRecommendation
        {
            Pillar = "Delivery",
            Title = "Test",
            Status = RecommendationStatus.Recommended,
            CreatedDate = Now - AssessmentRecommendation.StaleThreshold - TimeSpan.FromDays(1)
        };

        recommendation.IsStale(Now).ShouldBeTrue();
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

    [Test]
    public void IsStale_ShouldBeFalse_WhenNotCurrent()
    {
        var recommendation = new AssessmentRecommendation
        {
            Pillar = "Delivery",
            Title = "Test",
            Status = RecommendationStatus.Recommended,
            Current = false,
            CreatedDate = Now.AddDays(-90)
        };

        recommendation.IsStale(Now).ShouldBeFalse();
    }

    [Test]
    public void IsStale_ShouldBeFalse_WhenDraft()
    {
        var recommendation = new AssessmentRecommendation
        {
            Pillar = "Delivery",
            Title = "Test",
            Status = RecommendationStatus.Draft,
            CreatedDate = Now.AddDays(-90)
        };

        recommendation.IsStale(Now).ShouldBeFalse();
    }
}