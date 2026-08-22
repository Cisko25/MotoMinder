using MotoMinder.Services;

namespace MotoMinder;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new AppShell())
        {
            Title = "MotoMinder"
        };

        window.Resumed += async (_, _) => await ScheduleNotificationsAsync();

        return window;
    }

    protected override async void OnStart()
    {
        base.OnStart();
        await ScheduleNotificationsAsync();
    }

    private static async Task ScheduleNotificationsAsync()
    {
        try
        {
            var notifications = IPlatformApplication.Current?.Services.GetService<NotificationService>();
            if (notifications is null || !notifications.IsEnabled)
                return;

            await notifications.RequestPermissionAsync();
            await notifications.RescheduleAllAsync();
        }
        catch
        {
            // Notification failures must not crash the app
        }
    }
}
