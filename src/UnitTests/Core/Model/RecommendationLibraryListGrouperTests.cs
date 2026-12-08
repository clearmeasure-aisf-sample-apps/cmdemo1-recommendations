using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;
using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

public class RecommendationLibraryListGrouperTests
{
    [Test]
    public void GroupByPillar_Should_OrderByPillarLabel()
    {
        var items = new[]
        {
            new Recommendation { LibraryId = "P2-001", Pillar = "P2", Title = "B" },
            new Recommendation { LibraryId = "P1-001", Pillar = "P1", Title = "A" },
        };
        var pillars = new[]
        {
            new ReferenceListItem { ListKey = ReferenceListKeys.Pillar, ItemKey = "P1", DisplayLabel = "Pillar 1", SortOrder = 1 },
            new ReferenceListItem { ListKey = ReferenceListKeys.Pillar, ItemKey = "P2", DisplayLabel = "Pillar 2", SortOrder = 2 },
        };

        var groups = RecommendationLibraryListGrouper.GroupByPillar(items, pillars);

        groups.Count.ShouldBe(2);
        groups[0].PillarKey.ShouldBe("P1");
        groups[0].Items.Single().LibraryId.ShouldBe("P1-001");
    }
}
