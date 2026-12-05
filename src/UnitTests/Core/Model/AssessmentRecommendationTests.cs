using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class AssessmentRecommendationTests
{
    [Test]
    public void FromLibrary_WhenGivenItem_CopiesPillarTitleAndBody()
    {
        var library = new Recommendation
        {
            Id = Guid.NewGuid(),
            Pillar = "Delivery",
            Title = "Small increments",
            Body = "Ship often."
        };

        var derived = AssessmentRecommendation.FromLibrary(library);

        derived.Pillar.ShouldBe("Delivery");
        derived.Title.ShouldBe("Small increments");
        derived.Body.ShouldBe("Ship often.");
    }

    [Test]
    public void FromLibrary_WhenGivenItem_SetsSourceIdAndDraftStatus()
    {
        var library = new Recommendation
        {
            Id = Guid.NewGuid(),
            Pillar = "Architecture",
            Title = "Layers"
        };

        var derived = AssessmentRecommendation.FromLibrary(library);

        derived.LibraryRecommendationId.ShouldBe(library.Id);
        derived.Status.ShouldBe(RecommendationStatus.Draft);
    }

    [Test]
    public void FromLibrary_WhenCalledTwice_ProducesDistinctIds()
    {
        var library = new Recommendation { Id = Guid.NewGuid(), Pillar = "Delivery", Title = "X" };

        var first = AssessmentRecommendation.FromLibrary(library);
        var second = AssessmentRecommendation.FromLibrary(library);

        first.Id.ShouldNotBe(second.Id);
    }

    [Test]
    public void Constants_WhenDefined_MatchLibraryRecommendation()
    {
        AssessmentRecommendation.PillarMaxLength.ShouldBe(Recommendation.PillarMaxLength);
        AssessmentRecommendation.TitleMaxLength.ShouldBe(Recommendation.TitleMaxLength);
        AssessmentRecommendation.BodyMaxLength.ShouldBe(Recommendation.BodyMaxLength);
    }

    [Test]
    public void NewInstance_WhenDefaulted_StartsInDraft()
    {
        new AssessmentRecommendation().Status.ShouldBe(RecommendationStatus.Draft);
    }

    [Test]
    public void ShouldSetImplementationStatus_WhenAccepted()
    {
        var recommendation = ObjectMother.AcceptedAssessmentRecommendation();

        recommendation.SetImplementationStatus(ImplementationStatus.InProgress);

        recommendation.Implementation!.Status.ShouldBe(ImplementationStatus.InProgress);
    }

    [Test]
    public void ShouldThrowInvalidOperationException_WhenSetImplementationStatusOnDraft()
    {
        var recommendation = new AssessmentRecommendation
        {
            Pillar = "Delivery",
            Title = "Test",
            Status = RecommendationStatus.Draft
        };

        Should.Throw<InvalidOperationException>(
            () => recommendation.SetImplementationStatus(ImplementationStatus.InProgress));
    }
}
