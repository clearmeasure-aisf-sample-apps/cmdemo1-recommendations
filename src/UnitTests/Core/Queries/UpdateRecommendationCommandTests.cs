using ClearMeasure.Bootcamp.Core.Queries;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

[TestFixture]
public class UpdateRecommendationCommandTests
{
    [Test]
    public void Ctor_Should_StoreEditableFields()
    {
        var id = Guid.NewGuid();

        var command = new UpdateRecommendationCommand(id, "Be concise", "Body text", "High", false);

        command.Id.ShouldBe(id);
        command.Title.ShouldBe("Be concise");
        command.Body.ShouldBe("Body text");
        command.DefaultPriority.ShouldBe("High");
        command.Active.ShouldBeFalse();
    }

    [Test]
    public void Command_Should_BeRequestForRecommendationResult()
    {
        var command = new UpdateRecommendationCommand(Guid.NewGuid(), "T", null, null, true);

        command.ShouldBeAssignableTo<MediatR.IRequest<RecommendationResult>>();
    }
}