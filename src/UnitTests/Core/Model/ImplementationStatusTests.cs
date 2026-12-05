using ClearMeasure.Bootcamp.Core.Model;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class ImplementationStatusTests
{
    [Test]
    public void ShouldListAllStatusesInLifecycleOrder()
    {
        var items = ImplementationStatus.GetAllItems();

        items.Select(s => s.Code).ShouldBe(["NST", "INP", "BLK", "CPL", "ABN"]);
    }

    [Test]
    public void ShouldResolveByCode()
    {
        ImplementationStatus.FromCode("NST").ShouldBe(ImplementationStatus.NotStarted);
        ImplementationStatus.FromCode("INP").ShouldBe(ImplementationStatus.InProgress);
        ImplementationStatus.FromCode("BLK").ShouldBe(ImplementationStatus.Blocked);
        ImplementationStatus.FromCode("CPL").ShouldBe(ImplementationStatus.Completed);
        ImplementationStatus.FromCode("ABN").ShouldBe(ImplementationStatus.Abandoned);
    }
}
