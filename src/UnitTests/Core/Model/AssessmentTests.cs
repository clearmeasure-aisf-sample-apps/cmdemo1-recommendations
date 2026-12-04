using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.UnitTests;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class AssessmentTests
{
    [Test]
    public void IsOpen_Should_BeTrue_When_Draft()
    {
        ObjectMother.Assessment(status: AssessmentStatus.Draft).IsOpen().ShouldBeTrue();
    }

    [Test]
    public void IsOpen_Should_BeTrue_When_Active()
    {
        ObjectMother.Assessment(status: AssessmentStatus.Active).IsOpen().ShouldBeTrue();
    }

    [Test]
    public void IsOpen_Should_BeFalse_When_Closed()
    {
        ObjectMother.Assessment(status: AssessmentStatus.Closed).IsOpen().ShouldBeFalse();
    }
}
