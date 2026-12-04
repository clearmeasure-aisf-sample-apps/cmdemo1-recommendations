using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.StateCommands;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class RecommendationGetValidStateCommandsTests
{
    [Test]
    public void ShouldOfferOnlyRecommend_WhenDraftByCreator()
    {
        var creator = new Employee();
        var recommendation = NewRecommendation(r =>
        {
            r.Status = RecommendationStatus.Draft;
            r.Creator = creator;
        });

        var commands = recommendation.GetValidStateCommands(creator);

        commands.ShouldHaveSingleItem().ShouldBeOfType<DraftToRecommendedCommand>();
    }

    [Test]
    public void ShouldOfferNoCommands_WhenDraftBySomeoneElse()
    {
        var recommendation = NewRecommendation(r =>
        {
            r.Status = RecommendationStatus.Draft;
            r.Creator = new Employee();
        });

        recommendation.GetValidStateCommands(new Employee()).ShouldBeEmpty();
    }

    [Test]
    public void ShouldOfferAcceptAndReject_WhenRecommended()
    {
        var recommendation = NewRecommendation(r => r.Status = RecommendationStatus.Recommended);

        var commands = recommendation.GetValidStateCommands(new Employee());

        commands.Select(command => command.TransitionVerbPresentTense)
            .ShouldBe(["Accept", "Reject"]);
    }

    [Test]
    public void ShouldOfferNoCommands_WhenAcceptedOrRejected()
    {
        NewRecommendation(r => r.Status = RecommendationStatus.Accepted)
            .GetValidStateCommands(new Employee()).ShouldBeEmpty();
        NewRecommendation(r => r.Status = RecommendationStatus.Rejected)
            .GetValidStateCommands(new Employee()).ShouldBeEmpty();
    }

    private static AssessmentRecommendation NewRecommendation(Action<AssessmentRecommendation> configure)
    {
        var recommendation = new AssessmentRecommendation { Pillar = "Delivery", Title = "Test" };
        configure(recommendation);
        return recommendation;
    }
}
