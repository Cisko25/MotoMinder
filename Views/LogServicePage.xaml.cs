using MotoMinder.ViewModels;

namespace MotoMinder.Views;

public partial class LogServicePage : ContentPage
{
    public LogServicePage(LogServiceViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
