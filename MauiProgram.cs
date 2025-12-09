using CommunityToolkit.Maui;           // Toolkit initialization
using Microsoft.Maui.Controls.Maps;    // Maps support
using Microsoft.Extensions.Logging;   // logging
using HeatMapTracker.Services;        // Our services
using HeatMapTracker.Views;           // Our pages


namespace HeatMapTracker;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiMaps()                 // Enable Maps
            .UseMauiCommunityToolkit()     // Required for Toolkit
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // -------------------------------
        // Dependency Injection Registrations
        // -------------------------------

        // SQLite database service
        builder.Services.AddSingleton<LocationDatabase>();

        // GPS Tracking service
        builder.Services.AddSingleton<ILocationTrackingService, LocationTrackingService>();

        // Heat map UI page (DI injected)
        builder.Services.AddTransient<HeatMapPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
