using Bunit;
using ClearMeasure.Bootcamp.Core;
using ClearMeasure.Bootcamp.Core.FeatureFlags;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Services;
using ClearMeasure.Bootcamp.UI.Shared.Authentication;
using ClearMeasure.Bootcamp.UI.Shared.Services;
using ClearMeasure.Bootcamp.UnitTests.UI.Client.Authentication;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Palermo.BlazorMvc;

namespace ClearMeasure.Bootcamp.UnitTests.UI.Shared.Pages;

/// <summary>Shared bUnit DI for recommendation library page tests.</summary>
public static class RecommendationLibraryBunitContext
{
    public static BunitContext Create(StubBusRecommendationLibrary bus, Employee user) =>
        Create(bus, user, new StubFeatureFlags().With(FeatureFlagNames.RecommendationLibrary, true));

    public static BunitContext Create(StubBus bus, Employee user, StubFeatureFlags featureFlags)
    {
        var ctx = new BunitContext();
        ctx.Services.AddSingleton<IBus>(bus);
        ctx.Services.AddSingleton<IUiBus>(new StubUiBus());
        ctx.Services.AddSingleton<IFeatureFlags>(featureFlags);
        ctx.Services.AddSingleton<IUserSession>(new StubUserSession(user));
        ctx.Services.AddSingleton(TimeProvider.System);
        ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var bunitAuth = ctx.AddAuthorization();
        bunitAuth.SetAuthorized(user.UserName);
        var customAuth = new CustomAuthenticationStateProvider(new StubUserSessionStore());
        customAuth.Login(user.UserName).GetAwaiter().GetResult();
        ctx.Services.AddSingleton<AuthenticationStateProvider>(customAuth);
        ctx.Services.AddSingleton(customAuth);
        return ctx;
    }
}
