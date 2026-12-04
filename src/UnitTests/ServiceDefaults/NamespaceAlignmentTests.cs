using ClearMeasure.Bootcamp.Core.Queries;
using Recommendations.ServiceDefaults;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.ServiceDefaults;

[TestFixture]
public class NamespaceAlignmentTests
{
    [Test]
    public void EmployeeGetAllQuery_ShouldLiveInCoreQueriesNamespace()
    {
        typeof(EmployeeGetAllQuery).Namespace.ShouldBe("ClearMeasure.Bootcamp.Core.Queries");
    }

    [Test]
    public void ServiceDefaultsExtensions_ShouldLiveInRecommendationsServiceDefaultsNamespace()
    {
        typeof(Extensions).Namespace.ShouldBe("Recommendations.ServiceDefaults");
    }

    [Test]
    public void LogEntry_ShouldLiveInRecommendationsServiceDefaultsNamespace()
    {
        typeof(LogEntry).Namespace.ShouldBe("Recommendations.ServiceDefaults");
    }

    [Test]
    public void CorrelationIdMiddleware_ShouldLiveInRecommendationsServiceDefaultsNamespace()
    {
        typeof(CorrelationIdMiddleware).Namespace.ShouldBe("Recommendations.ServiceDefaults");
    }
}
