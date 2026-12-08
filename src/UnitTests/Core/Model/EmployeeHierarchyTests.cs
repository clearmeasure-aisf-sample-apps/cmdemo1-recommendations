using ClearMeasure.Bootcamp.Core.Model;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class EmployeeHierarchyTests
{
    [Test]
    public void WalkManagerIds_WhenChainExists_ReturnsManagersNearestFirst()
    {
        var top = Guid.Parse("11111111-1111-1111-1111-111111111101");
        var mid = Guid.Parse("11111111-1111-1111-1111-111111111102");
        var leaf = Guid.Parse("11111111-1111-1111-1111-111111111103");
        var links = new Dictionary<Guid, Guid?>
        {
            [top] = null,
            [mid] = top,
            [leaf] = mid,
        };

        var chain = EmployeeHierarchy.WalkManagerIds(leaf, mid, links);

        chain.Count.ShouldBe(2);
        chain[0].ShouldBe(mid);
        chain[1].ShouldBe(top);
    }

    [Test]
    public void WalkManagerIds_WhenCycle_StopsWithoutLooping()
    {
        var a = Guid.Parse("22222222-2222-2222-2222-222222222201");
        var b = Guid.Parse("22222222-2222-2222-2222-222222222202");
        var links = new Dictionary<Guid, Guid?> { [a] = b, [b] = a };

        var chain = EmployeeHierarchy.WalkManagerIds(a, b, links);

        chain.Count.ShouldBe(1);
        chain[0].ShouldBe(b);
    }
}
