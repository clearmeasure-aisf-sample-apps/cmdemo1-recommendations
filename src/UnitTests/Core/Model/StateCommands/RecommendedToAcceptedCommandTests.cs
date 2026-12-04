using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.StateCommands;
using ClearMeasure.Bootcamp.Core.Services;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model.StateCommands;

[TestFixture]
public class RecommendedToAcceptedCommandTests
{
    [Test]
    public void ShouldNotBeValidInWrongStatus()
    {
        var recommendation = new AssessmentRecommendation { Pillar = "Delivery", Title = "Test",  Status = RecommendationStatus.Draft };

        var command = new RecommendedToAcceptedCommand(recommendation, new Employee());

        command.IsValid().ShouldBeFalse();
    }

    [Test]
    public void ShouldBeValidOnRecommended()
    {
        var recommendation = new AssessmentRecommendation { Pillar = "Delivery", Title = "Test",  Status = RecommendationStatus.Recommended };

        var command = new RecommendedToAcceptedCommand(recommendation, new Employee());

        command.IsValid().ShouldBeTrue();
    }

    [Test]
    public void ShouldTransitionRecommendedToAcceptedAndStartImplementation()
    {
        var recommendation = new AssessmentRecommendation { Pillar = "Delivery", Title = "Test",  Status = RecommendationStatus.Recommended };

        var command = new RecommendedToAcceptedCommand(recommendation, new Employee());
        command.Execute(new StateCommandContext());

        recommendation.Status.ShouldBe(RecommendationStatus.Accepted);
        recommendation.Implementation.ShouldNotBeNull();
        recommendation.Implementation!.Status.ShouldBe(ImplementationStatus.NotStarted);
    }

    [Test]
    public void ShouldBeIdempotentOnReAccept()
    {
        var existing = new Implementation { Status = ImplementationStatus.InProgress };
        var recommendation = new AssessmentRecommendation { Pillar = "Delivery", Title = "Test",  Status = RecommendationStatus.Recommended, Implementation = existing };

        var command = new RecommendedToAcceptedCommand(recommendation, new Employee());
        command.Execute(new StateCommandContext());

        recommendation.Implementation.ShouldBeSameAs(existing);
        recommendation.Implementation!.Status.ShouldBe(ImplementationStatus.InProgress);
    }

    [Test]
    public void ShouldMatchPresentTenseVerb()
    {
        var command = new RecommendedToAcceptedCommand(new AssessmentRecommendation { Pillar = "Delivery", Title = "Test" }, new Employee());

        command.Matches("Accept").ShouldBeTrue();
        command.Matches("Reject").ShouldBeFalse();
    }

    [Test]
    public void ShouldReportForwardRoleAndBeginStatus()
    {
        var command = new RecommendedToAcceptedCommand(new AssessmentRecommendation { Pillar = "Delivery", Title = "Test" }, new Employee());

        command.Role.ShouldBe(CommandRole.Forward);
        command.GetBeginStatus().ShouldBe(RecommendationStatus.Recommended);
    }
}
