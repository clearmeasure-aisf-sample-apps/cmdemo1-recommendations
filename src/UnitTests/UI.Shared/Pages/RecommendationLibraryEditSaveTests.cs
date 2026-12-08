using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using MediatR;
using Microsoft.AspNetCore.Components;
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

    [Test]
    public void ShouldNavigateToCreatedItem_Should_BeTrue_When_CreateSucceeded()
    {
        var id = Guid.NewGuid();
        var result = RecommendationResult.Success(id, "ok");

        RecommendationLibraryEditSave.ShouldNavigateToCreatedItem(result, isNew: true).ShouldBeTrue();
    }

    [Test]
    public void ShouldNavigateToCreatedItem_Should_BeFalse_When_NotNew()
    {
        var result = RecommendationResult.Success(Guid.NewGuid(), "ok");

        RecommendationLibraryEditSave.ShouldNavigateToCreatedItem(result, isNew: false).ShouldBeFalse();
    }

    [Test]
    public void HasCreatedItemId_Should_BeFalse_When_CreateFailed()
    {
        RecommendationLibraryEditSave.HasCreatedItemId(RecommendationResult.Failure("nope")).ShouldBeFalse();
    }

    [Test]
    public void HasCreatedItemId_Should_BeFalse_When_IdMissing()
    {
        RecommendationLibraryEditSave.HasCreatedItemId(new RecommendationResult(true, "ok", null)).ShouldBeFalse();
    }

    [Test]
    public void NavigateAfterSave_Should_Navigate_When_CreateSucceeded()
    {
        var navigation = new StubNavigation();
        var id = Guid.NewGuid();

        RecommendationLibraryEditSave.NavigateAfterSave(
            navigation,
            RecommendationResult.Success(id, "ok"),
            isNew: true);

        navigation.LastUri.ShouldBe($"recommendations/library/{id}");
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

    private sealed class StubNavigation : NavigationManager
    {
        public string? LastUri { get; private set; }

        public StubNavigation()
        {
            Initialize("https://example.com/", "https://example.com/");
        }

        protected override void NavigateToCore(string uri, bool forceLoad) => LastUri = uri;
    }
}
