using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.FieldRules;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.WorkOrders.FieldRules;

[TestFixture]
public class RecommendationShapeRuleTests
{
    [Test]
    public void Validate_Should_RequireNonEmptyPillar()
    {
        RecommendationShapeRule.Validate("   ", "T", null).ShouldNotBeNull().ShouldContain("'Pillar' must not be empty.");
    }

    [Test]
    public void Validate_Should_FlagPillarTooLong()
    {
        var pillar = new string('x', Recommendation.PillarMaxLength + 1);

        RecommendationShapeRule.Validate(pillar, "T", null).ShouldNotBeNull().ShouldContain($"at most {Recommendation.PillarMaxLength}");
    }

    [Test]
    public void Validate_Should_RequireNonEmptyTitle()
    {
        RecommendationShapeRule.Validate("P", "", null).ShouldNotBeNull().ShouldContain("'Title' must not be empty.");
    }

    [Test]
    public void Validate_Should_FlagTitleTooLong()
    {
        var title = new string('y', Recommendation.TitleMaxLength + 1);

        RecommendationShapeRule.Validate("P", title, null).ShouldNotBeNull().ShouldContain($"at most {Recommendation.TitleMaxLength}");
    }

    [Test]
    public void Validate_Should_AllowNullAndShortBody()
    {
        RecommendationShapeRule.Validate("Delivery", "Be concise", null).ShouldBeNull();
        RecommendationShapeRule.Validate("Delivery", "Be concise", "short").ShouldBeNull();
    }

    [Test]
    public void Validate_Should_FlagBodyTooLong()
    {
        var body = new string('z', Recommendation.BodyMaxLength + 1);

        RecommendationShapeRule.Validate("P", "T", body).ShouldNotBeNull().ShouldContain($"at most {Recommendation.BodyMaxLength}");
    }

    [Test]
    public void Validate_Should_ReturnFirstFailingField()
    {
        RecommendationShapeRule.Validate("", "", null).ShouldNotBeNull().ShouldContain("'Pillar'");
        RecommendationShapeRule.Validate("P", "", new string('b', Recommendation.BodyMaxLength + 1))
            .ShouldNotBeNull().ShouldContain("'Title'");
    }

    [Test]
    public void Validate_Should_ReturnNullWhenAllPass()
    {
        RecommendationShapeRule.Validate("Delivery", "Be concise", "Some body").ShouldBeNull();
    }
}
