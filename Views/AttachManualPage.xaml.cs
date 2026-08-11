using MotoMinder.ViewModels;

namespace MotoMinder.Views;

public partial class AttachManualPage : ContentPage
{
    public AttachManualPage(AttachManualViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
