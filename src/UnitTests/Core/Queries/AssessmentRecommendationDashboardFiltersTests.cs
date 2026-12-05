using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class AssessmentRecommendationDashboardFiltersTests
{
    [Test]
    public void Apply_ShouldReturnQuery_WhenNoFiltersSet()
    {
        var items = SampleItems();
        AssessmentRecommendationDashboardFilters.Apply(items, new AssessmentRecommendationDashboardQuery())
            .Count().ShouldBe(3);
    }

    [Test]
    public void Apply_ShouldFilterByLifecycle_When_LifecycleKeySet()
    {
        var items = SampleItems();
        var filtered = AssessmentRecommendationDashboardFilters.Apply(items, new AssessmentRecommendationDashboardQuery
        {
            LifecycleKey = RecommendationStatus.Draft.Key
        });
        filtered.Single().Title.ShouldBe("Draft");
    }

    [Test]
    public void Apply_ShouldFilterByImplementation_When_ImplementationKeySet()
    {
        var items = SampleItems();
        var filtered = AssessmentRecommendationDashboardFilters.Apply(items, new AssessmentRecommendationDashboardQuery
        {
            ImplementationKey = ImplementationStatus.InProgress.Key
        });
        filtered.Single().Title.ShouldBe("In progress");
    }

    [Test]
    public void Apply_ShouldFilterByLifecycleAndImplementation_When_BothKeysSet()
    {
        var items = SampleItems();
        var filtered = AssessmentRecommendationDashboardFilters.Apply(items, new AssessmentRecommendationDashboardQuery
        {
            LifecycleKey = RecommendationStatus.Accepted.Key,
            ImplementationKey = ImplementationStatus.NotStarted.Key
        });
        filtered.Single().Title.ShouldBe("Accepted");
    }

    private static IQueryable<AssessmentRecommendation> SampleItems() =>
        new AssessmentRecommendation[]
        {
            new() { Pillar = "Delivery", Title = "Draft", Status = RecommendationStatus.Draft },
            new()
            {
                Pillar = "Delivery",
                Title = "Accepted",
                Status = RecommendationStatus.Accepted,
                ImplementationProgress = ImplementationStatus.NotStarted
            },
            new()
            {
                Pillar = "Delivery",
                Title = "In progress",
                Status = RecommendationStatus.Accepted,
                ImplementationProgress = ImplementationStatus.InProgress
            }
        }.AsQueryable();
}
