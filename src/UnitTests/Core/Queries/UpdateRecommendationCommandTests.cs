using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using MediatR;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Queries;

public class UpdateRecommendationCommandTests
{
    [Test]
    public void Ctor_Should_StoreEditableFields()
    {
        var id = Guid.NewGuid();
        var content = new RecommendationLibraryItemContent("Be concise", "Body text", "High", false);
        var command = new UpdateRecommendationCommand(id, content);

        command.Id.ShouldBe(id);
        command.Content.ShouldBe(content);
    }

    [Test]
    public void Command_Should_BeRequestForRecommendationResult()
    {
        var command = new UpdateRecommendationCommand(
            Guid.NewGuid(),
            new RecommendationLibraryItemContent(Title: "T"));
        command.ShouldBeAssignableTo<IRequest<RecommendationResult>>();
    }
}
