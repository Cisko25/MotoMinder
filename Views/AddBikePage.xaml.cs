using MotoMinder.ViewModels;

namespace MotoMinder.Views;

public partial class AddBikePage : ContentPage
{
    public AddBikePage(AddBikeViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
