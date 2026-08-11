using MotoMinder.Views;

namespace MotoMinder;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(AddBikePage), typeof(AddBikePage));
        Routing.RegisterRoute(nameof(BikeDetailPage), typeof(BikeDetailPage));
        Routing.RegisterRoute(nameof(LogServicePage), typeof(LogServicePage));
        Routing.RegisterRoute(nameof(AssessmentPage), typeof(AssessmentPage));
        Routing.RegisterRoute(nameof(CustomReminderPage), typeof(CustomReminderPage));
        Routing.RegisterRoute(nameof(AttachManualPage), typeof(AttachManualPage));
    }
}
