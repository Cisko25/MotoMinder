using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using MotoMinder.Services;
using MotoMinder.ViewModels;
using MotoMinder.Views;
#if !WINDOWS
using Plugin.LocalNotification;
#endif

namespace MotoMinder;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
#if !WINDOWS
            .UseLocalNotification()
#endif
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("Rajdhani-Regular.ttf",       "Rajdhani");
                fonts.AddFont("Rajdhani-Medium.ttf",        "RajdhaniMedium");
                fonts.AddFont("Rajdhani-SemiBold.ttf",      "RajdhaniSemi");
                fonts.AddFont("Rajdhani-Bold.ttf",          "RajdhaniBold");
                fonts.AddFont("RacingSansOne-Regular.ttf",  "Racing");
                fonts.AddFont("Michroma-Regular.ttf",       "Michroma");
                fonts.AddFont("ChakraPetch-Bold.ttf",       "ChakraPetch");

                // Numeric/dashboard alias points at ChakraPetch (static bold) for the
                // Orbitron-style dashboard vibe without the variable-font crashes WinUI hits.
                fonts.AddFont("ChakraPetch-Bold.ttf",       "Orbitron");

                // Legacy aliases so any XAML still referencing OpenSans keeps working.
                fonts.AddFont("Rajdhani-Regular.ttf",       "OpenSansRegular");
                fonts.AddFont("Rajdhani-SemiBold.ttf",      "OpenSansSemibold");
            });

        builder.Services.AddSingleton<MotoMinderDatabase>();
        builder.Services.AddSingleton<ScheduleService>();
        builder.Services.AddSingleton<ManualStorageService>();
        builder.Services.AddSingleton<NotificationService>();

        builder.Services.AddSingleton<GarageViewModel>();
        builder.Services.AddSingleton<GaragePage>();

        builder.Services.AddTransient<AddBikeViewModel>();
        builder.Services.AddTransient<AddBikePage>();

        builder.Services.AddTransient<BikeDetailViewModel>();
        builder.Services.AddTransient<BikeDetailPage>();

        builder.Services.AddTransient<LogServiceViewModel>();
        builder.Services.AddTransient<LogServicePage>();

        builder.Services.AddTransient<AssessmentViewModel>();
        builder.Services.AddTransient<AssessmentPage>();

        builder.Services.AddTransient<CustomReminderViewModel>();
        builder.Services.AddTransient<CustomReminderPage>();

        builder.Services.AddTransient<AttachManualViewModel>();
        builder.Services.AddTransient<AttachManualPage>();

        builder.Services.AddTransient<AboutPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
