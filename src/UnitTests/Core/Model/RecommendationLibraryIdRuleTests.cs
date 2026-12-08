using ClearMeasure.Bootcamp.Core.Model;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

public class RecommendationLibraryIdRuleTests
{
    [Test]
    public void Validate_Should_RequireNonEmptyId()
    {
        RecommendationLibraryIdRule.Validate(" ").ShouldNotBeNull().ShouldContain("empty");
        RecommendationLibraryIdRule.Validate(null).ShouldNotBeNull().ShouldContain("empty");
    }

    [Test]
    public void Validate_Should_EnforceMaxLength()
    {
        var tooLong = "P1-" + new string('0', Recommendation.LibraryIdMaxLength);
        RecommendationLibraryIdRule.Validate(tooLong).ShouldNotBeNull().ShouldContain("at most");
    }

    [TestCase("P1-001")]
    [TestCase("P5-999")]
    [TestCase("  P2-010  ")]
    public void Validate_Should_AcceptWellFormedIds(string libraryId)
    {
        RecommendationLibraryIdRule.Validate(libraryId).ShouldBeNull();
    }

    [TestCase("P0-001")]
    [TestCase("P6-001")]
    [TestCase("P1-01")]
    [TestCase("X1-001")]
    [TestCase("P1-001x")]
    public void Validate_Should_RejectMalformedIds(string libraryId)
    {
        RecommendationLibraryIdRule.Validate(libraryId).ShouldNotBeNull().ShouldContain("pattern");
    }
}
