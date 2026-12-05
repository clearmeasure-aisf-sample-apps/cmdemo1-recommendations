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

}
