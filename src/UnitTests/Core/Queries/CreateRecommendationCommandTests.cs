using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class CreateRecommendationCommandTests
{
    [Test]
    public void FindRuleViolations_Should_ReturnEmpty_WhenNoDuplicateInSamePillar()
    {
        var command = new CreateRecommendationCommand("Delivery", "Ship small", null);

        var violations = command.FindRuleViolations(
            [("Architecture", "Ship small"), ("Delivery", "Something else")]);

        violations.ShouldBeEmpty();
    }

    [Test]
    public void FindRuleViolations_Should_ReportDuplicate_WhenSamePillarAndTitleIgnoringCase()
    {
        var command = new CreateRecommendationCommand(" delivery ", "ship SMALL", null);

        var violations = command.FindRuleViolations([("Delivery", "Ship small")]);

        violations.ShouldHaveSingleItem();
        violations[0].ShouldContain("already exists");
    }

    [Test]
    public void FindRuleViolations_Should_ReportNone_WhenSameTitleInDifferentPillar()
    {
        var command = new CreateRecommendationCommand("Delivery", "Ship small", null);

        var violations = command.FindRuleViolations([("Architecture", "Ship small")]);

        violations.ShouldBeEmpty();
    }

    [Test]
    public void FindRuleViolations_Should_ReportDuplicate_WhenUpdatingOntoAnotherRow()
    {
        var command = new UpdateRecommendationCommand(Guid.NewGuid(), "Delivery", "Ship small", null);

        var violations = command.FindRuleViolations([("delivery", "SHIP SMALL")]);

        violations.ShouldHaveSingleItem();
    }
}
