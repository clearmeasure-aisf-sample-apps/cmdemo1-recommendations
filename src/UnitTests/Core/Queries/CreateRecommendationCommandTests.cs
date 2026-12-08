using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

public class CreateRecommendationCommandTests
{
    private static RecommendationLibraryItemContent Content(string title = "Title") =>
        new(title, null, null);

    [Test]
    public void FindRuleViolations_Should_ReturnEmpty_WhenLibraryIdIsUnique()
    {
        var command = new CreateRecommendationCommand("P1-001", "P1", Content("Ship small"));

        command.FindRuleViolations(["P2-002"]).ShouldBeEmpty();
    }

    [Test]
    public void FindRuleViolations_Should_ReportDuplicateLibraryIdIgnoringCase()
    {
        var command = new CreateRecommendationCommand(" p1-001 ", "P1", Content());

        command.FindRuleViolations(["P1-001"]).Single().ShouldContain("already in use");
    }
}
