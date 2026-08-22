using MotoMinder.Services;

namespace MotoMinder.Views;

public partial class AboutPage : ContentPage
{
    private readonly NotificationService _notifications;

    public bool IsNotificationEnabled { get; set; }

    public AboutPage(NotificationService notifications)
    {
        _notifications = notifications;
        IsNotificationEnabled = _notifications.IsEnabled;
        BindingContext = this;
        InitializeComponent();
    }

    private async void OnNotificationToggled(object? sender, ToggledEventArgs e)
    {
        _notifications.IsEnabled = e.Value;

        if (e.Value)
        {
            var granted = await _notifications.RequestPermissionAsync();
            if (!granted)
            {
                _notifications.IsEnabled = false;
                NotificationSwitch.IsToggled = false;
                await DisplayAlert(
                    "Permission required",
                    "MotoMinder needs notification permission to send service reminders. Please enable notifications in your device settings.",
                    "OK");
                return;
            }

            await _notifications.RescheduleAllAsync();
        }
    }

}
