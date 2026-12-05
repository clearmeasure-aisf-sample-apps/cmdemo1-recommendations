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
        var items = new[] { new AssessmentRecommendation { Pillar = "Delivery", Title = "A" } }.AsQueryable();
        var filtered = AssessmentRecommendationDashboardFilters.Apply(items, new AssessmentRecommendationDashboardQuery());
        filtered.Count().ShouldBe(1);
    }
}
