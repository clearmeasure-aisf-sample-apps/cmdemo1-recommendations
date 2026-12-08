using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class EmployeeHierarchyTests
{
    [Test]
    public void WalkManagers_WhenChainExists_ReturnsManagersBottomUp()
    {
        var top = EmployeeBuilder.Create("top").WithLastName("A").WithId(Guid.Parse("11111111-1111-1111-1111-111111111101")).Build();
        var mid = EmployeeBuilder.Create("mid").WithLastName("B").WithId(Guid.Parse("11111111-1111-1111-1111-111111111102")).Build();
        var leaf = EmployeeBuilder.Create("leaf").WithLastName("C").WithId(Guid.Parse("11111111-1111-1111-1111-111111111103")).Build();
        mid.ManagerId = top.Id;
        leaf.ManagerId = mid.Id;
        var employees = new Dictionary<Guid, Employee>
        {
            [top.Id] = top,
            [mid.Id] = mid,
            [leaf.Id] = leaf,
        };

        var chain = EmployeeHierarchy.WalkManagers(leaf, id => employees.GetValueOrDefault(id));

        chain.Count.ShouldBe(2);
        chain[0].Id.ShouldBe(mid.Id);
        chain[1].Id.ShouldBe(top.Id);
    }

    [Test]
    public void WalkManagers_WhenCycle_StopsWithoutLooping()
    {
        var a = EmployeeBuilder.Create("a").WithId(Guid.Parse("22222222-2222-2222-2222-222222222201")).Build();
        var b = EmployeeBuilder.Create("b").WithId(Guid.Parse("22222222-2222-2222-2222-222222222202")).Build();
        a.ManagerId = b.Id;
        b.ManagerId = a.Id;
        var employees = new Dictionary<Guid, Employee> { [a.Id] = a, [b.Id] = b };

        var chain = EmployeeHierarchy.WalkManagers(a, id => employees.GetValueOrDefault(id));

        chain.Count.ShouldBe(1);
        chain[0].Id.ShouldBe(b.Id);
    }
}
