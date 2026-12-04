using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class AssessmentsByClientQueryTests
{
    [Test]
    public void Query_Should_CarryClientId()
    {
        var clientId = Guid.NewGuid();

        var query = new AssessmentsByClientQuery(clientId);

        query.ClientId.ShouldBe(clientId);
    }
}
