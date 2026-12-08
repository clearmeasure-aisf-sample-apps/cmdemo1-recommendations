using ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;
using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

public class RecommendationLibraryNavigationRulesTests
{
    [Test]
    public void ShouldNavigateToCreatedItem_Should_BeTrue_When_CreateSucceeded()
    {
        var id = Guid.NewGuid();
        RecommendationLibraryNavigationRules.ShouldNavigateToCreatedItem(
            RecommendationResult.Success(id, "ok"),
            isNew: true).ShouldBeTrue();
    }

    [Test]
    public void ShouldNavigateToCreatedItem_Should_BeFalse_When_NotNew()
    {
        RecommendationLibraryNavigationRules.ShouldNavigateToCreatedItem(
            RecommendationResult.Success(Guid.NewGuid(), "ok"),
            isNew: false).ShouldBeFalse();
    }

    [Test]
    public void HasCreatedItemId_Should_BeFalse_When_CreateFailed()
    {
        RecommendationLibraryNavigationRules.HasCreatedItemId(RecommendationResult.Failure("nope")).ShouldBeFalse();
    }
}
