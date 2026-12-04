using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class UpdateRecommendationCommandTests
{
    [Test]
    public void Ctor_Should_StoreFields()
    {
        var id = Guid.NewGuid();

        var command = new UpdateRecommendationCommand(id, "Delivery", "Ship small", "Body text");

        command.Id.ShouldBe(id);
        command.Pillar.ShouldBe("Delivery");
        command.Title.ShouldBe("Ship small");
        command.Body.ShouldBe("Body text");
    }

    [Test]
    public void Ctor_Should_AllowNullBody()
    {
        var command = new UpdateRecommendationCommand(Guid.NewGuid(), "Delivery", "Ship small", null);

        command.Body.ShouldBeNull();
    }

    [Test]
    public void FindRuleViolations_Should_ReportDuplicate_WhenOtherRowMatchesIgnoringCase()
    {
        var command = new UpdateRecommendationCommand(Guid.NewGuid(), " delivery ", "ship SMALL", null);

        var violations = command.FindRuleViolations([("Delivery", "Ship small")]);

        violations.ShouldHaveSingleItem();
        violations[0].ShouldContain("already exists");
    }

    [Test]
    public void FindRuleViolations_Should_ReturnEmpty_WhenNoMatchingOtherRow()
    {
        var command = new UpdateRecommendationCommand(Guid.NewGuid(), "Delivery", "Ship small", null);

        var violations = command.FindRuleViolations([("Architecture", "Ship small")]);

        violations.ShouldBeEmpty();
    }
}
