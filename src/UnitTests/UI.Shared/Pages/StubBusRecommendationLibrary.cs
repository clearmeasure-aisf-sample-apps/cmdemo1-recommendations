using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using MediatR;

namespace ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;

/// <summary>Stub bus for recommendation library Blazor tests.</summary>
public sealed class StubBusRecommendationLibrary : StubBus
{
    public List<CreateRecommendationCommand> CreateCommands { get; } = [];

    public Recommendation[] Recommendations { get; init; } =
    [
        new()
        {
            Id = Guid.NewGuid(),
            LibraryId = "P1-001",
            Pillar = "P1",
            Title = "Be concise",
            Active = true,
        },
    ];

    public override Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
    {
        switch (request)
        {
            case ReferenceListQuery { ListKey: ReferenceListKeys.Pillar }:
                return Task.FromResult<TResponse>((TResponse)(object)new[]
                {
                    new ReferenceListItem { ListKey = ReferenceListKeys.Pillar, ItemKey = "P1", DisplayLabel = "Pillar 1", SortOrder = 1 },
                });
            case ReferenceListQuery { ListKey: ReferenceListKeys.Priority }:
                return Task.FromResult<TResponse>((TResponse)(object)new[]
                {
                    new ReferenceListItem { ListKey = ReferenceListKeys.Priority, ItemKey = "High", DisplayLabel = "High", SortOrder = 1 },
                });
            case RecommendationsQuery:
                return Task.FromResult<TResponse>((TResponse)(object)Recommendations);
            case CreateRecommendationCommand create:
                CreateCommands.Add(create);
                return Task.FromResult<TResponse>(
                    (TResponse)(object)RecommendationResult.Success(Guid.NewGuid(), "created"));
            case UpdateRecommendationCommand update:
                return Task.FromResult<TResponse>(
                    (TResponse)(object)RecommendationResult.Success(update.Id, "updated"));
        }

        return base.Send(request);
    }
}
