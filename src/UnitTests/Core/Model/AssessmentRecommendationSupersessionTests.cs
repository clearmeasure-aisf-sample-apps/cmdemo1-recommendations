using ClearMeasure.Bootcamp.Core.Model;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class AssessmentRecommendationSupersessionTests
{
    [Test]
    public void NewRecommendation_ShouldBeCurrentAndNotSuperseded()
    {
        var recommendation = new AssessmentRecommendation { Pillar = "Delivery", Title = "Test" };

        recommendation.Current.ShouldBeTrue();
        recommendation.IsSuperseded.ShouldBeFalse();
    }

    [Test]
    public void SupersedeBy_ShouldMarkPriorAsNotCurrent()
    {
        var prior = new AssessmentRecommendation { Pillar = "Delivery", Title = "Prior" };
        var replacement = new AssessmentRecommendation { Pillar = "Delivery", Title = "Replacement" };

        prior.SupersedeBy(replacement);

        prior.Current.ShouldBeFalse();
        prior.IsSuperseded.ShouldBeTrue();
    }

    [Test]
    public void SupersedeBy_ShouldPointPriorAtReplacement()
    {
        var prior = new AssessmentRecommendation { Pillar = "Delivery", Title = "Prior" };
        var replacement = new AssessmentRecommendation { Pillar = "Delivery", Title = "Replacement" };

        prior.SupersedeBy(replacement);

        prior.SupersededById.ShouldBe(replacement.Id);
        prior.SupersededBy.ShouldBeSameAs(replacement);
    }

    [Test]
    public void Replacement_ShouldRemainCurrentAfterSuperseding()
    {
        var prior = new AssessmentRecommendation { Pillar = "Delivery", Title = "Prior" };
        var replacement = new AssessmentRecommendation { Pillar = "Delivery", Title = "Replacement" };

        prior.SupersedeBy(replacement);

        replacement.Current.ShouldBeTrue();
        replacement.IsSuperseded.ShouldBeFalse();
    }
}
