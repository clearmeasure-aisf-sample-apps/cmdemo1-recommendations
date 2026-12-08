using ClearMeasure.Bootcamp.Core;
using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using ClearMeasure.Bootcamp.UI.Shared.Services;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using MediatR;
using Microsoft.AspNetCore.Components;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;

public class RecommendationLibraryEditLoadTests
{
    [Test]
    public void CanEditLibrary_Should_BeTrue_ForAdministrator()
    {
        var admin = EmployeeBuilder.Create("admin").WithProfile(UserProfile.Administrator).Build();

        RecommendationLibraryEditLoad.CanEditLibrary(admin).ShouldBeTrue();
    }

    [Test]
    public void CreateNewModel_Should_DefaultPillar_FromOptions()
    {
        var options = new List<RecommendationLibraryEdit.Option> { new("P2", "Pillar 2") };

        var model = RecommendationLibraryEditLoad.CreateNewModel(options);

        model.Pillar.ShouldBe("P2");
        model.Active.ShouldBeTrue();
    }

    [Test]
    public async Task LoadExistingModelAsync_Should_MapRecommendation()
    {
        var itemId = Guid.NewGuid();
        var bus = new StubRecommendationsBus(
        [
            new Recommendation
            {
                Id = itemId,
                LibraryId = "P1-001",
                Pillar = "P1",
                Title = "Title",
                DefaultPriority = "High",
                Active = true,
            },
        ]);

        var model = await RecommendationLibraryEditLoad.LoadExistingModelAsync(bus, itemId);

        var loaded = model.ShouldNotBeNull();
        loaded.Title.ShouldBe("Title");
        loaded.DefaultPriority.ShouldBe("High");
    }

    [Test]
    public async Task RedirectWhenFeatureDisabledAsync_Should_ReturnTrue_When_FlagOff()
    {
        var navigation = new RecordingNavigation();
        var flags = new StubFeatureFlags(enabled: false);

        var redirected = await RecommendationLibraryEditLoad.RedirectWhenFeatureDisabledAsync(flags, navigation);

        redirected.ShouldBeTrue();
        navigation.LastUri.ShouldBe("recommendations/library");
    }

    private sealed class StubRecommendationsBus(Recommendation[] items) : IBus
    {
        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request) =>
            request is RecommendationsQuery
                ? Task.FromResult<TResponse>((TResponse)(object)items)
                : throw new NotSupportedException();

        public Task<object?> Send(object request) => throw new NotSupportedException();
        public Task Publish(INotification notification) => Task.CompletedTask;
    }

    private sealed class StubFeatureFlags(bool enabled) : IFeatureFlags
    {
        public Task<bool> IsEnabledAsync(string flagName) => Task.FromResult(enabled);
    }

    private sealed class RecordingNavigation : NavigationManager
    {
        public string? LastUri { get; private set; }

        public RecordingNavigation()
        {
            Initialize("https://example.com/", "https://example.com/");
        }

        protected override void NavigateToCore(string uri, bool forceLoad) => LastUri = uri;
    }
}
