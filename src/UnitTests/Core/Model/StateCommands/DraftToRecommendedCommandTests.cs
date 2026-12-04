using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.StateCommands;
using ClearMeasure.Bootcamp.Core.Services;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model.StateCommands;

[TestFixture]
public class DraftToRecommendedCommandTests
{
    [Test]
    public void ShouldNotBeValidInWrongStatus()
    {
        var creator = new Employee();
        var recommendation = new AssessmentRecommendation { Pillar = "Delivery", Title = "Test",  Status = RecommendationStatus.Recommended, Creator = creator };

        var command = new DraftToRecommendedCommand(recommendation, creator);

        command.IsValid().ShouldBeFalse();
    }

    [Test]
    public void ShouldNotBeValidWithWrongEmployee()
    {
        var creator = new Employee();
        var other = new Employee();
        var recommendation = new AssessmentRecommendation { Pillar = "Delivery", Title = "Test",  Status = RecommendationStatus.Draft, Creator = creator };

        var command = new DraftToRecommendedCommand(recommendation, other);

        command.IsValid().ShouldBeFalse();
    }

    [Test]
    public void ShouldBeValidForCreatorOnDraft()
    {
        var creator = new Employee();
        var recommendation = new AssessmentRecommendation { Pillar = "Delivery", Title = "Test",  Status = RecommendationStatus.Draft, Creator = creator };

        var command = new DraftToRecommendedCommand(recommendation, creator);

        command.IsValid().ShouldBeTrue();
    }

    [Test]
    public void ShouldTransitionDraftToRecommended()
    {
        var creator = new Employee();
        var recommendation = new AssessmentRecommendation { Pillar = "Delivery", Title = "Test",  Status = RecommendationStatus.Draft, Creator = creator };

        var command = new DraftToRecommendedCommand(recommendation, creator);
        command.Execute(new StateCommandContext());

        recommendation.Status.ShouldBe(RecommendationStatus.Recommended);
    }

    [Test]
    public void ShouldMatchPresentTenseVerb()
    {
        var command = new DraftToRecommendedCommand(new AssessmentRecommendation { Pillar = "Delivery", Title = "Test" }, new Employee());

        command.Matches("Recommend").ShouldBeTrue();
        command.Matches("Accept").ShouldBeFalse();
        command.TransitionVerbPresentTense.ShouldBe("Recommend");
    }

    [Test]
    public void ShouldReportForwardRoleAndBeginStatus()
    {
        var command = new DraftToRecommendedCommand(new AssessmentRecommendation { Pillar = "Delivery", Title = "Test" }, new Employee());

        command.Role.ShouldBe(CommandRole.Forward);
        command.GetBeginStatus().ShouldBe(RecommendationStatus.Draft);
    }
}
