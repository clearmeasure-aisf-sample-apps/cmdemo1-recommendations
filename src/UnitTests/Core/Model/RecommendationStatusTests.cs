using ClearMeasure.Bootcamp.Core.Model;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class RecommendationStatusTests
{
    [Test]
    public void ShouldListAllStatusesInLifecycleOrder()
    {
        var items = RecommendationStatus.GetAllItems();

        items.Select(s => s.Code).ShouldBe(["DRF", "REC", "ACC", "REJ"]);
    }

    [Test]
    public void ShouldResolveByCodeOrdinalAndTrimmed()
    {
        RecommendationStatus.FromCode("DRF").ShouldBe(RecommendationStatus.Draft);
        RecommendationStatus.FromCode(" REC ").ShouldBe(RecommendationStatus.Recommended);
        RecommendationStatus.FromCode("ACC").ShouldBe(RecommendationStatus.Accepted);
        RecommendationStatus.FromCode("REJ").ShouldBe(RecommendationStatus.Rejected);
    }

    [Test]
    public void ShouldResolveByKeyCaseInsensitive()
    {
        RecommendationStatus.FromKey("draft").ShouldBe(RecommendationStatus.Draft);
        RecommendationStatus.FromKey("ACCEPTED").ShouldBe(RecommendationStatus.Accepted);
    }

    [Test]
    public void ShouldThrowOnUnknownCodeOrKey()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => RecommendationStatus.FromCode("XXX"));
        Should.Throw<ArgumentOutOfRangeException>(() => RecommendationStatus.FromKey("nope"));
        Should.Throw<ArgumentNullException>(() => RecommendationStatus.FromCode(null));
        Should.Throw<ArgumentNullException>(() => RecommendationStatus.FromKey(null));
    }

    [Test]
    public void ShouldEqualByCodeAndExposeDisplay()
    {
        RecommendationStatus.Draft.Equals(RecommendationStatus.FromCode("DRF")).ShouldBeTrue();
        RecommendationStatus.Rejected.Equals(RecommendationStatus.Accepted).ShouldBeFalse();
        RecommendationStatus.Accepted.Display.ShouldBe("Accepted");
    }

    [Test]
    public void Draft_WhenDefault_IsDraftOnNewAssessmentRecommendation()
    {
        new AssessmentRecommendation().Status.ShouldBe(RecommendationStatus.Draft);
    }
}
