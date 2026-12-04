using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.StateCommands;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model.StateCommands;

[TestFixture]
public class SetImplementationStatusCommandTests
{
    [Test]
    public void ShouldBeValid_WhenRecommendationIsAccepted()
    {
        var command = new SetImplementationStatusCommand(
            ObjectMother.AcceptedAssessmentRecommendation(),
            ImplementationStatus.InProgress,
            new Employee());

        command.IsValid().ShouldBeTrue();
    }

    [Test]
    public void ShouldNotBeValid_WhenRecommendationIsDraft()
    {
        var command = new SetImplementationStatusCommand(
            ObjectMother.AssessmentRecommendation(RecommendationStatus.Draft, "Delivery", "Test"),
            ImplementationStatus.InProgress,
            new Employee());

        command.IsValid().ShouldBeFalse();
    }

    [Test]
    public void ShouldSetImplementationStatus_WhenExecuteOnAcceptedRecommendation()
    {
        var recommendation = ObjectMother.AcceptedAssessmentRecommendation();
        var command = new SetImplementationStatusCommand(recommendation, ImplementationStatus.Completed, new Employee());

        command.Execute();

        recommendation.Implementation!.Status.ShouldBe(ImplementationStatus.Completed);
    }

    [Test]
    public void ShouldThrowInvalidOperationException_WhenExecuteOnDraftRecommendation()
    {
        var recommendation = ObjectMother.AssessmentRecommendation(RecommendationStatus.Draft, "Delivery", "Test");
        var command = new SetImplementationStatusCommand(recommendation, ImplementationStatus.InProgress, new Employee());

        Should.Throw<InvalidOperationException>(() => command.Execute());
    }

    [Test]
    public void ResultShouldCarryRecommendationAndStatus()
    {
        var recommendation = ObjectMother.AcceptedAssessmentRecommendation();
        var result = new SetImplementationStatusCommandResult(recommendation, ImplementationStatus.Blocked);

        result.Recommendation.ShouldBeSameAs(recommendation);
        result.ImplementationStatus.ShouldBe(ImplementationStatus.Blocked);
    }
}
