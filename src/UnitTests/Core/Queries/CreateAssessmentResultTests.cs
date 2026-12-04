using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class CreateAssessmentResultTests
{
    [Test]
    public void Success_Should_CarryIdAndMessage()
    {
        var id = Guid.NewGuid();

        var result = new CreateAssessmentResult(true, "Saved", id);

        result.Succeeded.ShouldBeTrue();
        result.Id.ShouldBe(id);
        result.Message.ShouldBe("Saved");
    }

    [Test]
    public void Failure_Should_HaveNoId()
    {
        var result = new CreateAssessmentResult(false, "Rejected", null);

        result.Succeeded.ShouldBeFalse();
        result.Id.ShouldBeNull();
        result.Message.ShouldBe("Rejected");
    }
}
