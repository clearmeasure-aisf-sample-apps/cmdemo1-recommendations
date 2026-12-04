using ClearMeasure.Bootcamp.Core.Model;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class ImplementationStatusTests
{
    [Test]
    public void ShouldResolveEveryCanonicalStatusByCode()
    {
        foreach (var status in ImplementationStatus.GetAllItems())
        {
            ImplementationStatus.FromCode(status.Code).ShouldBe(status);
        }
    }

    [Test]
    public void ShouldIncludeBlockedCompletedAndAbandoned()
    {
        ImplementationStatus.GetAllItems().ShouldContain(ImplementationStatus.Blocked);
        ImplementationStatus.GetAllItems().ShouldContain(ImplementationStatus.Completed);
        ImplementationStatus.GetAllItems().ShouldContain(ImplementationStatus.Abandoned);
    }
}
