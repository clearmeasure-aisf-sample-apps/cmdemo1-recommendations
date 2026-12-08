using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.UI.Shared.Components.RecommendationLibrary;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;

public class RecommendationLibraryGroupsLogicTests
{
    [Test]
    public void ResolveStatus_Should_BeLoading_When_GroupsNull()
    {
        RecommendationLibraryGroupsLogic.ResolveStatus(null)
            .ShouldBe(RecommendationLibraryStatusPanel.LibraryLoadStatus.Loading);
    }

    [Test]
    public void ResolveStatus_Should_BeEmpty_When_NoGroups()
    {
        RecommendationLibraryGroupsLogic.ResolveStatus([])
            .ShouldBe(RecommendationLibraryStatusPanel.LibraryLoadStatus.Empty);
    }

    [Test]
    public void ResolveStatus_Should_BeReady_When_GroupsPresent()
    {
        var groups = new List<RecommendationLibrary.PillarGroup>
        {
            new("P1", "P1", [new Recommendation { LibraryId = "P1-001", Title = "T", Pillar = "P1" }]),
        };

        RecommendationLibraryGroupsLogic.ResolveStatus(groups)
            .ShouldBe(RecommendationLibraryStatusPanel.LibraryLoadStatus.Ready);
    }
}
