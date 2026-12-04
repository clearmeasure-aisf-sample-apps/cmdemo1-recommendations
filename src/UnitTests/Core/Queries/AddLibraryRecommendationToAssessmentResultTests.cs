using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class AddLibraryRecommendationToAssessmentResultTests
{
    [Test]
    public void Success_Should_CarryIdAndMessage()
    {
        var id = Guid.NewGuid();

        var result = AddLibraryRecommendationToAssessmentResult.Success(id, "Added");

        result.Succeeded.ShouldBeTrue();
        result.RecommendationId.ShouldBe(id);
        result.Message.ShouldBe("Added");
    }

    [Test]
    public void Failure_Should_HaveNoId()
    {
        var result = AddLibraryRecommendationToAssessmentResult.Failure("Rejected");

        result.Succeeded.ShouldBeFalse();
        result.RecommendationId.ShouldBeNull();
        result.Message.ShouldBe("Rejected");
    }
}
