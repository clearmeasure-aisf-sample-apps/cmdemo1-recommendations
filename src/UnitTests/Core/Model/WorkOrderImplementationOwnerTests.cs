using ClearMeasure.Bootcamp.Core.Model;
using Shouldly;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class WorkOrderImplementationOwnerTests
{
    [Test]
    public void NewWorkOrder_ShouldHaveNoImplementationOwner()
    {
        var order = new WorkOrder();

        order.HasImplementationOwner.ShouldBeFalse();
        order.ImplementationOwner.ShouldBeNull();
        order.ImplementationOwnerKind.ShouldBeNull();
        order.ImplementationOwnerDealReference.ShouldBeNull();
    }

    [Test]
    public void SetImplementationOwner_ClientInHouse_ShouldShowClientOwnership()
    {
        var order = ObjectMother.AcceptedRecommendation();

        order.SetImplementationOwner(ImplementationOwner.ClientInHouse);

        order.HasImplementationOwner.ShouldBeTrue();
        order.ImplementationOwner.ShouldNotBeNull();
        order.ImplementationOwner!.IsClientInHouse.ShouldBeTrue();
        order.ImplementationOwner.IsClearMeasure.ShouldBeFalse();
        order.ImplementationOwner.DealReference.ShouldBeNull();
        order.ImplementationOwnerKind.ShouldBe(ImplementationOwnerKind.ClientInHouse);
        order.ImplementationOwnerDealReference.ShouldBeNull();
        order.ImplementationOwner.Display.ShouldBe("Client in-house");
    }

    [Test]
    public void SetImplementationOwner_ClearMeasureWithDealReference_ShouldShowClearMeasureOwnership_AndTheReference()
    {
        var order = ObjectMother.AcceptedRecommendation();

        order.SetImplementationOwner(ImplementationOwner.ClearMeasure("ENG-2044"));

        order.HasImplementationOwner.ShouldBeTrue();
        order.ImplementationOwner.ShouldNotBeNull();
        order.ImplementationOwner!.IsClearMeasure.ShouldBeTrue();
        order.ImplementationOwner.IsClientInHouse.ShouldBeFalse();
        order.ImplementationOwner.DealReference.ShouldBe("ENG-2044");
        order.ImplementationOwnerKind.ShouldBe(ImplementationOwnerKind.ClearMeasure);
        order.ImplementationOwnerDealReference.ShouldBe("ENG-2044");
        order.ImplementationOwner.Display.ShouldBe("Clear Measure (ENG-2044)");
    }

    [Test]
    public void SetImplementationOwner_ShouldThrow_WhenNull()
    {
        var order = ObjectMother.AcceptedRecommendation();

        Should.Throw<ArgumentNullException>(() => order.SetImplementationOwner(null!));
    }

    [Test]
    public void ClearImplementationOwner_ShouldResetOwnerColumns()
    {
        var order = ObjectMother.AcceptedRecommendation(owner: ImplementationOwner.ClearMeasure("ENG-2044"));

        order.ClearImplementationOwner();

        order.HasImplementationOwner.ShouldBeFalse();
        order.ImplementationOwner.ShouldBeNull();
        order.ImplementationOwnerKind.ShouldBeNull();
        order.ImplementationOwnerDealReference.ShouldBeNull();
    }

    [Test]
    public void SetImplementationOwner_ClientInHouse_ShouldClearAnyPriorDealReference()
    {
        var order = ObjectMother.AcceptedRecommendation(owner: ImplementationOwner.ClearMeasure("ENG-2044"));

        order.SetImplementationOwner(ImplementationOwner.ClientInHouse);

        order.ImplementationOwnerKind.ShouldBe(ImplementationOwnerKind.ClientInHouse);
        order.ImplementationOwnerDealReference.ShouldBeNull();
        order.ImplementationOwner!.IsClientInHouse.ShouldBeTrue();
    }

    [Test]
    public void Builder_OwnedByClearMeasure_ShouldRecordOwnerOnBuild()
    {
        var order = WorkOrderBuilder.Create().OwnedByClearMeasure("ENG-2044").Build();

        order.ImplementationOwner!.IsClearMeasure.ShouldBeTrue();
        order.ImplementationOwner.DealReference.ShouldBe("ENG-2044");
    }

    [Test]
    public void Builder_OwnedByClientInHouse_ShouldRecordOwnerOnBuild()
    {
        var order = WorkOrderBuilder.Create().OwnedByClientInHouse().Build();

        order.ImplementationOwner!.IsClientInHouse.ShouldBeTrue();
        order.ImplementationOwner.DealReference.ShouldBeNull();
    }
}
