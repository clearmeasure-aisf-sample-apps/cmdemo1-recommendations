using ClearMeasure.Bootcamp.Core.Model;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class AssessmentRecommendationImplementationStatusTests
{
    [Test]
    public void ShouldSetImplementationStatus_When_Accepted()
    {
        var recommendation = AcceptedRecommendation();

        recommendation.SetImplementationStatus(ImplementationStatus.InProgress);

        recommendation.Implementation!.Status.ShouldBe(ImplementationStatus.InProgress);
    }

    [Test]
    public void ShouldThrowInvalidOperationException_When_NotAccepted()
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

    private static AssessmentRecommendation AcceptedRecommendation()
    {
        var recommendation = new AssessmentRecommendation
        {
            Pillar = "Delivery",
            Title = "Test",
            Status = RecommendationStatus.Accepted
        };
        recommendation.StartImplementation();
        return recommendation;
    }
}
