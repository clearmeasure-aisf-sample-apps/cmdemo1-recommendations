using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

public class RecommendationLibraryGroupsLogicTests
{
    [Test]
    public void ResolveStatus_Should_BeLoading_When_GroupsNull()
    {
        RecommendationLibraryGroupsLogic.ResolveStatus(null)
            .ShouldBe(RecommendationLibraryGroupStatus.Loading);
    }

    [Test]
    public void ResolveStatus_Should_BeEmpty_When_NoGroups()
    {
        RecommendationLibraryGroupsLogic.ResolveStatus([])
            .ShouldBe(RecommendationLibraryGroupStatus.Empty);
    }

    [Test]
    public void ResolveStatus_Should_BeReady_When_GroupsPresent()
    {
        var groups = new List<PillarGroup>
        {
            new("P1", "P1", [new Recommendation { LibraryId = "P1-001", Title = "T", Pillar = "P1" }]),
        };

        RecommendationLibraryGroupsLogic.ResolveStatus(groups)
            .ShouldBe(RecommendationLibraryGroupStatus.Ready);
    }
}
