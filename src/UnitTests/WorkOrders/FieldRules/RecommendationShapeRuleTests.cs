using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.FieldRules;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.WorkOrders.FieldRules;

[TestFixture]
public class RecommendationShapeRuleTests
{
    [Test]
    public void PillarError_Should_RequireNonEmpty()
    {
        RecommendationShapeRule.PillarError("   ").ShouldBe(RecommendationShapeRule.PillarRequiredMessage);
    }

    [Test]
    public void PillarError_Should_FlagTooLong()
    {
        var pillar = new string('x', Recommendation.PillarMaxLength + 1);

        RecommendationShapeRule.PillarError(pillar).ShouldContain($"at most {Recommendation.PillarMaxLength}");
    }

    [Test]
    public void PillarError_Should_PassValid()
    {
        RecommendationShapeRule.PillarError("Delivery").ShouldBeNull();
    }

    [Test]
    public void TitleError_Should_RequireNonEmpty()
    {
        RecommendationShapeRule.TitleError("").ShouldBe(RecommendationShapeRule.TitleRequiredMessage);
    }

    [Test]
    public void TitleError_Should_FlagTooLong()
    {
        var title = new string('y', Recommendation.TitleMaxLength + 1);

        RecommendationShapeRule.TitleError(title).ShouldContain($"at most {Recommendation.TitleMaxLength}");
    }

    [Test]
    public void TitleError_Should_PassValid()
    {
        RecommendationShapeRule.TitleError("Be concise").ShouldBeNull();
    }

    [Test]
    public void BodyError_Should_AllowNullAndShort()
    {
        RecommendationShapeRule.BodyError(null).ShouldBeNull();
        RecommendationShapeRule.BodyError("short").ShouldBeNull();
    }

    [Test]
    public void BodyError_Should_FlagTooLong()
    {
        var body = new string('z', Recommendation.BodyMaxLength + 1);

        RecommendationShapeRule.BodyError(body).ShouldContain($"at most {Recommendation.BodyMaxLength}");
    }

    [Test]
    public void Validate_Should_ReturnFirstFailingField()
    {
        RecommendationShapeRule.Validate("", "T", null).ShouldBe(RecommendationShapeRule.PillarRequiredMessage);
        RecommendationShapeRule.Validate("P", "", null).ShouldBe(RecommendationShapeRule.TitleRequiredMessage);
        RecommendationShapeRule.Validate("P", "T", new string('b', Recommendation.BodyMaxLength + 1))
            .ShouldContain("Body");
    }

    [Test]
    public void Validate_Should_ReturnNullWhenAllPass()
    {
        RecommendationShapeRule.Validate("Delivery", "Be concise", "Some body").ShouldBeNull();
    }
}
