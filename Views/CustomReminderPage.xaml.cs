using MotoMinder.ViewModels;

namespace MotoMinder.Views;

public partial class CustomReminderPage : ContentPage
{
    public CustomReminderPage(CustomReminderViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
