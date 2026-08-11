using MotoMinder.ViewModels;

namespace MotoMinder.Views;

public partial class AssessmentPage : ContentPage
{
    private readonly AssessmentViewModel _vm;

    public AssessmentPage(AssessmentViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadCommand.ExecuteAsync(null);
    }
}
