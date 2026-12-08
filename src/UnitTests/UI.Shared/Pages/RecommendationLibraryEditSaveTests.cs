using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using MediatR;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;

public class RecommendationLibraryEditSaveTests
{
    [Test]
    public async Task SaveAsync_Should_SendCreate_When_NewItem()
    {
        var bus = new RecordingBus();
        var model = new RecommendationLibraryEdit.EditModel
        {
            LibraryId = "P1-001",
            Pillar = "P1",
            Title = "Title",
        };

        await RecommendationLibraryEditSave.SaveAsync(bus, model, isNew: true, itemId: null);

        bus.LastCreate.ShouldNotBeNull();
        bus.LastCreate.LibraryId.ShouldBe("P1-001");
        bus.LastCreate.Content.Title.ShouldBe("Title");
    }

    [Test]
    public async Task SaveAsync_Should_SendUpdate_When_Editing()
    {
        var bus = new RecordingBus();
        var id = Guid.NewGuid();
        var model = new RecommendationLibraryEdit.EditModel { Title = "Revised" };

        await RecommendationLibraryEditSave.SaveAsync(bus, model, isNew: false, itemId: id);

        bus.LastUpdate.ShouldNotBeNull();
        bus.LastUpdate.Id.ShouldBe(id);
    }

    private sealed class RecordingBus : StubBus
    {
        public CreateRecommendationCommand? LastCreate { get; private set; }
        public UpdateRecommendationCommand? LastUpdate { get; private set; }

        public override Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
        {
            switch (request)
            {
                case CreateRecommendationCommand create:
                    LastCreate = create;
                    return Task.FromResult<TResponse>(
                        (TResponse)(object)RecommendationResult.Success(Guid.NewGuid(), "ok"));
                case UpdateRecommendationCommand update:
                    LastUpdate = update;
                    return Task.FromResult<TResponse>(
                        (TResponse)(object)RecommendationResult.Success(update.Id, "ok"));
            }

            return base.Send(request);
        }
    }
}
