using ClearMeasure.Bootcamp.Core.Model;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class ReferenceListDefaultsTests
{
    [Test]
    public void Should_OrderPillarValues_BySortOrder()
    {
        var pillars = ReferenceListDefaults.CreateSeedItems()
            .Where(row => row.ListKey == ReferenceListKeys.Pillar)
            .OrderBy(row => row.SortOrder)
            .ToArray();

        pillars.Length.ShouldBe(5);
        pillars.Select(row => row.ItemKey).ShouldBe(["P1", "P2", "P3", "P4", "P5"]);
        pillars[0].DisplayLabel.ShouldBe("Pillar 1");
    }

    [Test]
    public void Should_FlagA40Client_AsContractClient()
    {
        var a40 = ReferenceListDefaults.CreateSeedItems()
            .Single(row => row is { ListKey: ReferenceListKeys.AccountStage, ItemKey: "A40" });

        a40.Semantics.HasFlag(ReferenceListItemSemantics.ContractClientAccountStage).ShouldBeTrue();
    }

    [Test]
    public void Should_UseDistinctListAndItemKeys()
    {
        var items = ReferenceListDefaults.CreateSeedItems();
        items.Select(row => (row.ListKey, row.ItemKey)).Distinct().Count().ShouldBe(items.Count);
    }

    [Test]
    public void Should_LeavePillarSemanticsUnset_When_DefaultSeedRows()
    {
        var pillar = ReferenceListDefaults.CreateSeedItems()
            .First(row => row is { ListKey: ReferenceListKeys.Pillar, ItemKey: "P1" });

        pillar.Semantics.ShouldBe(ReferenceListItemSemantics.None);
    }
}
