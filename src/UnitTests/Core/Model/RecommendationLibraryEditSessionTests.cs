using ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using ClearMeasure.Bootcamp.UnitTests.UI.Client.Authentication;
using ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

public class RecommendationLibraryEditSessionTests
{
    [Test]
    public async Task SaveWhenAllowed_Should_ReturnNull_When_CannotEdit()
    {
        var bus = new StubBusRecommendationLibrary();
        var outcome = await RecommendationLibraryEditSession.SaveWhenAllowedAsync(
            bus,
            new RecommendationLibraryEditSaveRequest(new RecommendationLibraryItemEditModel(), CanEdit: false, IsNew: true, null));

        outcome.ShouldBeNull();
    }

    [Test]
    public async Task SaveAsync_Should_ReturnNavigateId_When_CreateSucceeded()
    {
        var bus = new StubBusRecommendationLibrary();
        var model = new RecommendationLibraryItemEditModel { LibraryId = "P1-011", Pillar = "P1", Title = "T" };
        var outcome = await RecommendationLibraryEditSession.SaveAsync(bus, model, isNew: true, itemId: null);

        outcome!.NavigateToCreatedItemId.ShouldNotBeNull();
    }
}
