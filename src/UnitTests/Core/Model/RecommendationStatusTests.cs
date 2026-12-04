using ClearMeasure.Bootcamp.Core.Model;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class RecommendationStatusTests
{
    [Test]
    public void Values_WhenDefined_AreSequentialBytes()
    {
        int draft = (int)RecommendationStatus.Draft;
        int recommended = (int)RecommendationStatus.Recommended;
        int accepted = (int)RecommendationStatus.Accepted;
        int rejected = (int)RecommendationStatus.Rejected;

        draft.ShouldBe(0);
        recommended.ShouldBe(1);
        accepted.ShouldBe(2);
        rejected.ShouldBe(3);
    }

    [Test]
    public void Draft_WhenDefault_IsZero()
    {
        new AssessmentRecommendation().Status.ShouldBe(RecommendationStatus.Draft);
    }
}
