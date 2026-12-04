using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class AssessmentByIdQueryTests
{
    [Test]
    public void Query_Should_CarryId()
    {
        var id = Guid.NewGuid();

        var query = new AssessmentByIdQuery(id);

        query.Id.ShouldBe(id);
    }
}
