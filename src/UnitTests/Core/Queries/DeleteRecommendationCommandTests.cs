using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class DeleteRecommendationCommandTests
{
    [Test]
    public void Ctor_Should_StoreId()
    {
        var id = Guid.NewGuid();

        var command = new DeleteRecommendationCommand(id);

        command.Id.ShouldBe(id);
    }

    [Test]
    public void Command_Should_BeRequestForRecommendationResult()
    {
        var command = new DeleteRecommendationCommand(Guid.NewGuid());

        command.ShouldBeAssignableTo<MediatR.IRequest<RecommendationResult>>();
    }
}
