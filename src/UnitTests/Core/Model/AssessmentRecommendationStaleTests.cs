<<<<<<< HEAD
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
        var recommendation = Recommendation(RecommendationStatus.Draft);
        recommendation.ChangeStatus(RecommendationStatus.Recommended);
        recommendation.RecordProgress(Now);
        recommendation.LastProgressedDate.ShouldBe(Now);
    }

    [Test]
    public void EffectiveLastProgressed_ShouldPreferLastProgressedDate()
    {
        Recommendation(RecommendationStatus.Draft, Now.AddDays(-10), Now)
            .EffectiveLastProgressed.ShouldBe(Now);
    }

    [Test]
    public void EffectiveLastProgressed_ShouldFallBackToCreatedDate()
    {
        var created = Now.AddDays(-5);
        Recommendation(RecommendationStatus.Draft, created).EffectiveLastProgressed.ShouldBe(created);
    }

    [Test]
    public void EffectiveLastProgressed_ShouldUseMinValue_WhenNoDates()
    {
        Recommendation(RecommendationStatus.Draft).EffectiveLastProgressed.ShouldBe(DateTime.MinValue);
    }

    [Test]
    public void IsStale_ShouldBeTrue_WhenOpenCurrentAndPastThreshold()
    {
        var old = Now - AssessmentRecommendation.StaleThreshold - TimeSpan.FromDays(1);
        Recommendation(RecommendationStatus.Recommended, old).IsStale(Now).ShouldBeTrue();
    }

    [Test]
    public void IsStale_ShouldBeFalse_WhenRecentlyProgressed()
    {
        Recommendation(RecommendationStatus.Recommended, Now, Now).IsStale(Now).ShouldBeFalse();
    }

    [Test]
    public void IsStale_ShouldBeFalse_WhenNotCurrent()
    {
        Recommendation(RecommendationStatus.Recommended, Now.AddDays(-90), current: false)
            .IsStale(Now).ShouldBeFalse();
    }

    [Test]
    public void IsStale_ShouldBeFalse_WhenDraft()
    {
        Recommendation(RecommendationStatus.Draft, Now.AddDays(-90)).IsStale(Now).ShouldBeFalse();
    }

    private static AssessmentRecommendation Recommendation(
        RecommendationStatus status,
        DateTime? created = null,
        DateTime? lastProgressed = null,
        bool current = true) =>
        new()
        {
            Pillar = "Delivery",
            Title = "Test",
            Status = status,
            Current = current,
            CreatedDate = created,
            LastProgressedDate = lastProgressed
        };
}
=======

>>>>>>> d340ce2 (fix: final newline on AssessmentRecommendationStaleTests)

