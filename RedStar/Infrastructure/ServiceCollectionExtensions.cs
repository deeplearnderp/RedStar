using Microsoft.Extensions.DependencyInjection;
using RedStar.Services;
using RedStar.ViewModels;

namespace RedStar.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRedStarServices(this IServiceCollection services)
    {
        services.AddSingleton<ILoggingService, LoggingService>();
        services.AddSingleton<ISessionService, SessionService>();
        services.AddSingleton<ITelemetryService, MockTelemetryService>();
        services.AddSingleton<INavigationService>(sp =>
        {
            var provider = sp;
            return new NavigationService(route => route.ToLowerInvariant() switch
            {
                "dashboard" => provider.GetRequiredService<DashboardViewModel>(),
                _ => ActivatorUtilities.CreateInstance<PlaceholderViewModel>(provider, GetPlaceholderTitle(route))
            });
        });

        services.AddTransient<DashboardViewModel>();
        services.AddTransient<PlaceholderViewModel>();
        services.AddSingleton<TopBarViewModel>();
        services.AddSingleton<NavigationViewModel>();
        services.AddSingleton<TelemetryPanelViewModel>();
        services.AddSingleton<ConsoleViewModel>();
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<MainWindow>();

        return services;
    }

    private static string GetPlaceholderTitle(string route) => route.ToLowerInvariant() switch
    {
        "map" => "Tactical Map",
        "navigation" => "Navigation",
        "waypoints" => "Waypoints",
        "routes" => "Routes",
        "dungeon" => "Dungeon Learning",
        "vision" => "Vision",
        "overlay" => "Overlay",
        "telemetry" => "Telemetry",
        "settings" => "Settings",
        _ => "Module"
    };
}
