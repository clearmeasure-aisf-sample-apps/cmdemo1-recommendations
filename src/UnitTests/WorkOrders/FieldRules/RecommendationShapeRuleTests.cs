using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.FieldRules;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.WorkOrders.FieldRules;

public class RecommendationShapeRuleTests
{
    private static RecommendationLibraryItemContent Content(
        string title = "T",
        string? body = null,
        string? priority = null) => new(title, body, priority);

    [Test]
    public void ValidateForCreate_Should_RequireLibraryIdAndPillar()
    {
        RecommendationShapeRule.ValidateForCreate(" ", "P1", Content()).ShouldNotBeNull();
        RecommendationShapeRule.ValidateForCreate("P1-001", " ", Content()).ShouldNotBeNull();
    }

    [Test]
    public void ValidateForCreate_Should_FlagFieldsTooLong()
    {
        var pillar = new string('x', Recommendation.PillarMaxLength + 1);
        RecommendationShapeRule.ValidateForCreate("P1-001", pillar, Content())
            .ShouldNotBeNull().ShouldContain("'Pillar'");

        var title = new string('x', Recommendation.TitleMaxLength + 1);
        RecommendationShapeRule.ValidateForCreate("P1-001", "P1", Content(title))
            .ShouldNotBeNull().ShouldContain("'Title'");
    }

    [Test]
    public void ValidateForUpdate_Should_ValidateEditableFieldsOnly()
    {
        RecommendationShapeRule.ValidateForUpdate(Content("")).ShouldNotBeNull().ShouldContain("'Title'");
        RecommendationShapeRule.ValidateForUpdate(Content("Title")).ShouldBeNull();
    }

    [Test]
    public void ValidateForCreate_Should_ReturnNullWhenAllPass()
    {
        RecommendationShapeRule.ValidateForCreate(
            "P1-001",
            "P1",
            Content("Be concise", "Some body", "High")).ShouldBeNull();
    }
}
