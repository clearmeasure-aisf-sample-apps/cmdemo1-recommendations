using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class RecommendationsByClientTests
{
    [Test]
    public void ShouldExposeRowFields_WhenConstructed()
    {
        var created = new DateTime(2026, 1, 15, 12, 0, 0, DateTimeKind.Utc);
        var row = new RecommendationsByClient("Acme Corp", "Title", "Body", created);

        row.Client.ShouldBe("Acme Corp");
        row.Title.ShouldBe("Title");
        row.Description.ShouldBe("Body");
        row.CreatedDate.ShouldBe(created);
    }
}
