using ClearMeasure.Bootcamp.Core;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.UI.Api.Controllers;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.UI.Api;

[TestFixture]
public class RecommendationsByClientControllerTests
{
    [Test]
    public async Task Get_Should_SendRecommendationsByClientQuery()
    {
        var bus = new StubBus();
        var controller = new RecommendationsByClientController(bus)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };

        var result = await controller.Get("Acme Corp");

        result.ShouldBeOfType<OkObjectResult>();
        bus.Requests.Single().ShouldBeOfType<RecommendationsByClientQuery>().Client.ShouldBe("Acme Corp");
    }

    private sealed class StubBus : IBus
    {
        public List<object> Requests { get; } = [];

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
        {
            Requests.Add(request);
            return Task.FromResult((TResponse)(object)Array.Empty<RecommendationsByClient>());
        }

        public Task<object?> Send(object request) => throw new NotSupportedException();

        public Task Publish(INotification notification) => Task.CompletedTask;
    }
}
