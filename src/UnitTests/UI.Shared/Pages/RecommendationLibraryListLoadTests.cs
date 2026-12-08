using ClearMeasure.Bootcamp.Core;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.UI.Shared.Pages;
using MediatR;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;

public class RecommendationLibraryListLoadTests
{
    [Test]
    public async Task GroupByPillarAsync_Should_OrderByPillarLabel()
    {
        var bus = new LibraryListBus(
        [
            new Recommendation { LibraryId = "P2-001", Pillar = "P2", Title = "B", Active = true },
            new Recommendation { LibraryId = "P1-001", Pillar = "P1", Title = "A", Active = true },
        ]);

        var groups = await RecommendationLibraryListLoad.GroupByPillarAsync(bus);

        groups.Count.ShouldBe(2);
        groups[0].PillarKey.ShouldBe("P1");
        groups[0].Items.Single().LibraryId.ShouldBe("P1-001");
    }

    private sealed class LibraryListBus(Recommendation[] items) : IBus
    {
        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request) =>
            request switch
            {
                ReferenceListQuery { ListKey: ReferenceListKeys.Pillar } =>
                    Task.FromResult<TResponse>((TResponse)(object)new[]
                    {
                        new ReferenceListItem { ListKey = ReferenceListKeys.Pillar, ItemKey = "P1", DisplayLabel = "Pillar 1", SortOrder = 1 },
                        new ReferenceListItem { ListKey = ReferenceListKeys.Pillar, ItemKey = "P2", DisplayLabel = "Pillar 2", SortOrder = 2 },
                    }),
                RecommendationsQuery => Task.FromResult<TResponse>((TResponse)(object)items),
                _ => throw new NotSupportedException(),
            };

        public Task<object?> Send(object request) => throw new NotSupportedException();
        public Task Publish(INotification notification) => Task.CompletedTask;
    }
}
