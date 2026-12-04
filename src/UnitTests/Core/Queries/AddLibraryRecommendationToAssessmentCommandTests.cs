using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class AddLibraryRecommendationToAssessmentCommandTests
{
    [Test]
    public void New_WhenConstructed_CarriesBothIds()
    {
        var assessmentId = Guid.NewGuid();
        var libraryId = Guid.NewGuid();

        var command = new AddLibraryRecommendationToAssessmentCommand(assessmentId, libraryId);

        command.AssessmentId.ShouldBe(assessmentId);
        command.LibraryRecommendationId.ShouldBe(libraryId);
    }
}
