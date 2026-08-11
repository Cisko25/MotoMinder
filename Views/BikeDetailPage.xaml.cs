using MotoMinder.ViewModels;

namespace MotoMinder.Views;

public partial class BikeDetailPage : ContentPage
{
    private readonly BikeDetailViewModel _vm;
    private HeroLayout _appliedLayout = HeroLayout.None;

    public BikeDetailPage(BikeDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;

        SizeChanged += OnPageSizeChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        ApplyHeroLayoutForWidth(Width);
        await _vm.LoadCommand.ExecuteAsync(null);
    }

    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        ApplyHeroLayoutForWidth(Width);
    }

    private enum HeroLayout { None, Compact, Medium, Wide }

    private void ApplyHeroLayoutForWidth(double width)
    {
        if (width <= 0) return;

        HeroLayout target;
        if (width < 520) target = HeroLayout.Compact;
        else if (width < 820) target = HeroLayout.Medium;
        else target = HeroLayout.Wide;

        if (target == _appliedLayout) return;
        _appliedLayout = target;

        switch (target)
        {
            case HeroLayout.Compact:
                BikeIconTile.WidthRequest = 74;
                BikeIconTile.HeightRequest = 74;
                BikeIconImage.WidthRequest = 56;
                BikeIconImage.HeightRequest = 56;
                DetailTitle.FontSize = 20;
                DetailSubtitle.FontSize = 12.5;

                DetailInner.MaximumWidthRequest = double.PositiveInfinity;
                DetailInner.HorizontalOptions = LayoutOptions.Fill;

                DetailShine.HeightRequest = 180;
                DetailShine.WidthRequest = 38;
                DetailShine.Opacity = 0.26;
                DetailCircleRose.WidthRequest = 170;
                DetailCircleRose.HeightRequest = 170;
                DetailCircleRose.Opacity = 0.22;
                break;

            case HeroLayout.Medium:
                BikeIconTile.WidthRequest = 92;
                BikeIconTile.HeightRequest = 92;
                BikeIconImage.WidthRequest = 68;
                BikeIconImage.HeightRequest = 68;
                DetailTitle.FontSize = 24;
                DetailSubtitle.FontSize = 13.5;

                DetailInner.MaximumWidthRequest = 720;
                DetailInner.HorizontalOptions = LayoutOptions.Center;

                DetailShine.HeightRequest = 220;
                DetailShine.WidthRequest = 46;
                DetailShine.Opacity = 0.3;
                DetailCircleRose.WidthRequest = 220;
                DetailCircleRose.HeightRequest = 220;
                DetailCircleRose.Opacity = 0.26;
                break;

            case HeroLayout.Wide:
            default:
                BikeIconTile.WidthRequest = 108;
                BikeIconTile.HeightRequest = 108;
                BikeIconImage.WidthRequest = 82;
                BikeIconImage.HeightRequest = 82;
                DetailTitle.FontSize = 30;
                DetailSubtitle.FontSize = 15;

                DetailInner.MaximumWidthRequest = 880;
                DetailInner.HorizontalOptions = LayoutOptions.Center;

                DetailShine.HeightRequest = 240;
                DetailShine.WidthRequest = 52;
                DetailShine.Opacity = 0.26;
                DetailCircleRose.WidthRequest = 260;
                DetailCircleRose.HeightRequest = 260;
                DetailCircleRose.Opacity = 0.22;
                break;
        }
    }
}
