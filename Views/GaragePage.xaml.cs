using MotoMinder.Behaviors;
using MotoMinder.ViewModels;

namespace MotoMinder.Views;

public partial class GaragePage : ContentPage
{
    private readonly GarageViewModel _vm;
    private bool _entranceAnimated;
    private HeroLayout _appliedLayout = HeroLayout.None;

    public GaragePage(GarageViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;

        StatBikes.Opacity = 0;
        StatOverdue.Opacity = 0;
        StatDueSoon.Opacity = 0;

        SizeChanged += OnPageSizeChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        ApplyHeroLayoutForWidth(Width);
        await _vm.LoadCommand.ExecuteAsync(null);

        // Ensure elements are visible when returning from other pages (e.g. AddBikePage)
        if (_vm.HasBikes)
        {
            ListStack.Opacity = 1;
            ListStack.TranslationY = 0;
        }
        else
        {
            EmptyState.Opacity = 1;
            EmptyState.TranslationY = 0;
        }

        if (!_entranceAnimated)
        {
            _entranceAnimated = true;
            RunEntrance();
        }
        else
        {
            StatBikes.Opacity = 1;
            StatOverdue.Opacity = 1;
            StatDueSoon.Opacity = 1;
        }
    }

    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        ApplyHeroLayoutForWidth(Width);
    }

    private void RunEntrance()
    {
        FadeInBehavior.PlayStaggered(StatBikes, duration: 420, delay: 180, offsetY: 18);
        FadeInBehavior.PlayStaggered(StatOverdue, duration: 420, delay: 270, offsetY: 18);
        FadeInBehavior.PlayStaggered(StatDueSoon, duration: 420, delay: 360, offsetY: 18);

        if (_vm.HasBikes)
        {
            FadeInBehavior.PlayStaggered(ListStack, duration: 500, delay: 460, offsetY: 22);
        }
        else
        {
            FadeInBehavior.PlayStaggered(EmptyState, duration: 500, delay: 460, offsetY: 22);
        }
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
                HeroBike.WidthRequest = 130;
                HeroBike.HeightRequest = 92;
                HeroKicker.FontSize = 8.5;
                HeroKicker.CharacterSpacing = 3;
                HeroTitle.FontSize = 26;
                HeroTagline.FontSize = 12.5;

                HeroInner.MaximumWidthRequest = double.PositiveInfinity;
                HeroInner.HorizontalOptions = LayoutOptions.Fill;

                HeroShine.HeightRequest = 180;
                HeroShine.WidthRequest = 40;
                HeroShine.Opacity = 0.28;

                HeroCircleRose.WidthRequest = 180;
                HeroCircleRose.HeightRequest = 180;
                HeroCircleRose.Opacity = 0.22;
                HeroCircleAmber.Opacity = 0.10;
                break;

            case HeroLayout.Medium:
                HeroBike.WidthRequest = 180;
                HeroBike.HeightRequest = 124;
                HeroKicker.FontSize = 9.5;
                HeroKicker.CharacterSpacing = 3.5;
                HeroTitle.FontSize = 34;
                HeroTagline.FontSize = 13.5;

                HeroInner.MaximumWidthRequest = 720;
                HeroInner.HorizontalOptions = LayoutOptions.Center;

                HeroShine.HeightRequest = 220;
                HeroShine.WidthRequest = 48;
                HeroShine.Opacity = 0.32;

                HeroCircleRose.WidthRequest = 220;
                HeroCircleRose.HeightRequest = 220;
                HeroCircleRose.Opacity = 0.26;
                HeroCircleAmber.Opacity = 0.14;
                break;

            case HeroLayout.Wide:
            default:
                HeroBike.WidthRequest = 240;
                HeroBike.HeightRequest = 164;
                HeroKicker.FontSize = 10.5;
                HeroKicker.CharacterSpacing = 4;
                HeroTitle.FontSize = 46;
                HeroTagline.FontSize = 15;

                HeroInner.MaximumWidthRequest = 880;
                HeroInner.HorizontalOptions = LayoutOptions.Center;

                HeroShine.HeightRequest = 240;
                HeroShine.WidthRequest = 54;
                HeroShine.Opacity = 0.28;

                HeroCircleRose.WidthRequest = 260;
                HeroCircleRose.HeightRequest = 260;
                HeroCircleRose.Opacity = 0.24;
                HeroCircleAmber.Opacity = 0.14;
                break;
        }
    }
}
