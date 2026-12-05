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

    [Test]
    public void Equals_ShouldReturnFalse_WhenOtherIsNull()
    {
        ImplementationOwner.ClientInHouse.Equals(null).ShouldBeFalse();
    }

    [Test]
    public void Equals_Object_ShouldBoxAndCompare()
    {
        object boxed = ImplementationOwner.ClientInHouse;

        ImplementationOwner.ClientInHouse.Equals(boxed).ShouldBeTrue();
        ImplementationOwner.ClientInHouse.Equals(ImplementationOwner.ClearMeasure("ENG-1")).ShouldBeFalse();
    }

    [Test]
    public void EqualityOperators_ShouldHandleNullSides()
    {
        ImplementationOwner left = ImplementationOwner.ClientInHouse;
        ImplementationOwner? right = null;

        (left == right).ShouldBeFalse();
        (right == left).ShouldBeFalse();
        (left != right).ShouldBeTrue();
        ((ImplementationOwner?)null == null).ShouldBeTrue();
    }

    [Test]
    public void FromPersisted_NullKind_ReturnsNull()
    {
        ImplementationOwner.FromPersisted(null, "ENG-2044").ShouldBeNull();
    }

    [Test]
    public void FromPersisted_ClientInHouse_ReturnsCanonicalInstance()
    {
        ImplementationOwner.FromPersisted(ImplementationOwnerKind.ClientInHouse, "ignored")!
            .ShouldBe(ImplementationOwner.ClientInHouse);
    }

    [Test]
    public void FromPersisted_ClearMeasureWithoutDealReference_DisplayIsClearMeasureOnly()
    {
        var owner = ImplementationOwner.FromPersisted(ImplementationOwnerKind.ClearMeasure, null)!;

        owner.Display.ShouldBe("Clear Measure");
        owner.DealReference.ShouldBeNull();
    }

    [Test]
    public void FromPersisted_ClearMeasureWithDealReference_PreservesReference()
    {
        var owner = ImplementationOwner.FromPersisted(ImplementationOwnerKind.ClearMeasure, "ENG-99")!;

        owner.DealReference.ShouldBe("ENG-99");
        owner.Display.ShouldBe("Clear Measure (ENG-99)");
    }
}
