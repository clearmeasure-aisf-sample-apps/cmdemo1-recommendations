using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class RecommendationResultTests
{
    [Test]
    public void Success_Should_CarryIdAndMessage()
    {
        var id = Guid.NewGuid();

        var result = RecommendationResult.Success(id, "Saved");

        result.Succeeded.ShouldBeTrue();
        result.Id.ShouldBe(id);
        result.Message.ShouldBe("Saved");
    }

    [Test]
    public void Failure_Should_HaveNoId()
    {
        var result = RecommendationResult.Failure("Rejected");

        result.Succeeded.ShouldBeFalse();
        result.Id.ShouldBeNull();
        result.Message.ShouldBe("Rejected");
    }
}
