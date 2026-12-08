using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.FieldRules;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.WorkOrders.FieldRules;

[TestFixture]
public class RecommendationShapeRuleTests
{
    [Test]
    public void ValidateForCreate_Should_RequireLibraryIdAndPillar()
    {
        RecommendationShapeRule.ValidateForCreate(" ", "P1", "T", null, null)
            .ShouldNotBeNull().ShouldContain("LibraryId");
        RecommendationShapeRule.ValidateForCreate("P1-001", " ", "T", null, null)
            .ShouldNotBeNull().ShouldContain("'Pillar'");
    }

    [Test]
    public void ValidateForCreate_Should_FlagFieldsTooLong()
    {
        var pillar = new string('x', Recommendation.PillarMaxLength + 1);
        RecommendationShapeRule.ValidateForCreate("P1-001", pillar, "T", null, null)
            .ShouldNotBeNull().ShouldContain($"at most {Recommendation.PillarMaxLength}");

        var title = new string('y', Recommendation.TitleMaxLength + 1);
        RecommendationShapeRule.ValidateForCreate("P1-001", "P1", title, null, null)
            .ShouldNotBeNull().ShouldContain($"at most {Recommendation.TitleMaxLength}");
    }

    [Test]
    public void ValidateForUpdate_Should_ValidateEditableFieldsOnly()
    {
        RecommendationShapeRule.ValidateForUpdate("", null, null).ShouldNotBeNull().ShouldContain("'Title'");
        RecommendationShapeRule.ValidateForUpdate("Title", null, null).ShouldBeNull();
    }

    [Test]
    public void ValidateForCreate_Should_ReturnNullWhenAllPass()
    {
        RecommendationShapeRule.ValidateForCreate("P1-001", "P1", "Be concise", "Some body", "High").ShouldBeNull();
    }
}