using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class CreateRecommendationCommandTests
{
    [Test]
    public void FindRuleViolations_Should_ReturnEmpty_WhenLibraryIdIsUnique()
    {
        var command = new CreateRecommendationCommand("P1-001", "P1", "Ship small", null, null);

        command.FindRuleViolations(["P2-001"]).ShouldBeEmpty();
    }

    [Test]
    public void FindRuleViolations_Should_ReportDuplicateLibraryIdIgnoringCase()
    {
        var command = new CreateRecommendationCommand(" p1-001 ", "P1", "Title", null, null);

        command.FindRuleViolations(["P1-001"]).ShouldHaveSingleItem().ShouldContain("already in use");
    }
}