using ClearMeasure.Bootcamp.Core.Model;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class ImplementationOwnerTests
{
    [Test]
    public void ClientInHouse_ShouldBeClientOwnership_WithoutDealReference()
    {
        var owner = ImplementationOwner.ClientInHouse;

        owner.IsClientInHouse.ShouldBeTrue();
        owner.IsClearMeasure.ShouldBeFalse();
        owner.Kind.ShouldBe(ImplementationOwnerKind.ClientInHouse);
        owner.DealReference.ShouldBeNull();
        owner.Display.ShouldBe("Client in-house");
    }

    [Test]
    public void ClearMeasure_WithDealReference_ShouldBeClearMeasureOwnership_WithTheReference()
    {
        var owner = ImplementationOwner.ClearMeasure("ENG-2044");

        owner.IsClientInHouse.ShouldBeFalse();
        owner.IsClearMeasure.ShouldBeTrue();
        owner.Kind.ShouldBe(ImplementationOwnerKind.ClearMeasure);
        owner.DealReference.ShouldBe("ENG-2044");
        owner.Display.ShouldBe("Clear Measure (ENG-2044)");
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void ClearMeasure_WithoutDealReference_ShouldThrow(string? reference)
    {
        Should.Throw<ArgumentException>(() => ImplementationOwner.ClearMeasure(reference!));
    }

    [Test]
    public void ClearMeasure_DealReferenceOverLimit_ShouldThrow()
    {
        var tooLong = new string('x', ImplementationOwner.DealReferenceMaxLength + 1);

        Should.Throw<ArgumentOutOfRangeException>(() => ImplementationOwner.ClearMeasure(tooLong));
    }

    [Test]
    public void ClearMeasure_DealReferenceAtLimit_ShouldBeAccepted()
    {
        var atLimit = new string('x', ImplementationOwner.DealReferenceMaxLength);

        var owner = ImplementationOwner.ClearMeasure(atLimit);

        owner.DealReference!.Length.ShouldBe(ImplementationOwner.DealReferenceMaxLength);
    }

    [Test]
    public void ClearMeasure_DealReference_ShouldBeTrimmed()
    {
        var owner = ImplementationOwner.ClearMeasure("  ENG-2044  ");

        owner.DealReference.ShouldBe("ENG-2044");
    }

    [Test]
    public void ToString_ShouldReturnDisplay()
    {
        ImplementationOwner.ClearMeasure("ENG-2044").ToString().ShouldBe("Clear Measure (ENG-2044)");
        ImplementationOwner.ClientInHouse.ToString().ShouldBe("Client in-house");
    }

    [Test]
    public void Equality_ShouldBeByKindAndDealReference()
    {
        ImplementationOwner.ClearMeasure("ENG-2044").ShouldBe(ImplementationOwner.ClearMeasure("ENG-2044"));
        ImplementationOwner.ClearMeasure("ENG-2044").ShouldNotBe(ImplementationOwner.ClearMeasure("ENG-9999"));
        ImplementationOwner.ClientInHouse.ShouldBe(ImplementationOwner.ClientInHouse);
        ImplementationOwner.ClearMeasure("ENG-2044").ShouldNotBe(ImplementationOwner.ClientInHouse);
    }
}
