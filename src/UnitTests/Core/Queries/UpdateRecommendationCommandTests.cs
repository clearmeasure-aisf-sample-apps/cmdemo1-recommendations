using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class UpdateRecommendationCommandTests
{
    [Test]
    public void Ctor_Should_StoreAllFields()
    {
        var id = Guid.NewGuid();

        var command = new UpdateRecommendationCommand(id, "Delivery", "Be concise", "Body text");

        command.Id.ShouldBe(id);
        command.Pillar.ShouldBe("Delivery");
        command.Title.ShouldBe("Be concise");
        command.Body.ShouldBe("Body text");
    }

    [Test]
    public void Command_Should_BeRequestForRecommendationResult()
    {
        var command = new UpdateRecommendationCommand(Guid.NewGuid(), "P", "T", null);

        command.ShouldBeAssignableTo<MediatR.IRequest<RecommendationResult>>();
    }

    [Test]
    public void FindRuleViolations_Should_FlagDuplicateIgnoringCase()
    {
        var command = new UpdateRecommendationCommand(Guid.NewGuid(), "Delivery", "Be concise", null);

        var violations = command.FindRuleViolations(new[] { ("delivery", "be CONCISE") });

        violations.ShouldHaveSingleItem().ShouldContain("already exists");
    }

    [Test]
    public void FindRuleViolations_Should_PassWhenNoDuplicate()
    {
        var command = new UpdateRecommendationCommand(Guid.NewGuid(), "Delivery", "Be concise", null);

        var violations = command.FindRuleViolations(new[] { ("Architecture", "Other") });

        violations.ShouldBeEmpty();
    }
}
