using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.StateCommands;
using ClearMeasure.Bootcamp.Core.Services;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model.StateCommands;

[TestFixture]
public class RecommendedToRejectedCommandTests
{
    [Test]
    public void ShouldNotBeValidInWrongStatus()
    {
        var recommendation = new AssessmentRecommendation { Pillar = "Delivery", Title = "Test",  Status = RecommendationStatus.Draft };

        var command = new RecommendedToRejectedCommand(recommendation, new Employee());

        command.IsValid().ShouldBeFalse();
    }

    [Test]
    public void ShouldBeValidOnRecommended()
    {
        var recommendation = new AssessmentRecommendation { Pillar = "Delivery", Title = "Test",  Status = RecommendationStatus.Recommended };

        var command = new RecommendedToRejectedCommand(recommendation, new Employee());

        command.IsValid().ShouldBeTrue();
    }

    [Test]
    public void ShouldTransitionRecommendedToRejected()
    {
        var recommendation = new AssessmentRecommendation { Pillar = "Delivery", Title = "Test",  Status = RecommendationStatus.Recommended };

        var command = new RecommendedToRejectedCommand(recommendation, new Employee());
        command.Execute(new StateCommandContext());

        recommendation.Status.ShouldBe(RecommendationStatus.Rejected);
        recommendation.Implementation.ShouldBeNull();
    }

    [Test]
    public void ShouldMatchPresentTenseVerb()
    {
        var command = new RecommendedToRejectedCommand(new AssessmentRecommendation { Pillar = "Delivery", Title = "Test" }, new Employee());

        command.Matches("Reject").ShouldBeTrue();
        command.Matches("Accept").ShouldBeFalse();
    }

    [Test]
    public void ShouldReportDestructiveRoleAndBeginStatus()
    {
        var command = new RecommendedToRejectedCommand(new AssessmentRecommendation { Pillar = "Delivery", Title = "Test" }, new Employee());

        command.Role.ShouldBe(CommandRole.Destructive);
        command.GetBeginStatus().ShouldBe(RecommendationStatus.Recommended);
    }
}
