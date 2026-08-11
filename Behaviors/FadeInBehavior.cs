namespace MotoMinder.Behaviors;

/// <summary>
/// Fades and slides a <see cref="VisualElement"/> in from the bottom when it
/// is first realized on screen. Uses the low-level <see cref="Animation"/>
/// pipeline (rather than the Task-based FadeTo/TranslateTo extension methods)
/// because the awaiter continuation on the Task-based API is what has been
/// crashing WinUI whenever the underlying peer is disposed mid-flight.
/// </summary>
public class FadeInBehavior : Behavior<VisualElement>
{
    public static readonly BindableProperty DelayProperty =
        BindableProperty.Create(nameof(Delay), typeof(uint), typeof(FadeInBehavior), 0u);

    public static readonly BindableProperty DurationProperty =
        BindableProperty.Create(nameof(Duration), typeof(uint), typeof(FadeInBehavior), 380u);

    public static readonly BindableProperty OffsetYProperty =
        BindableProperty.Create(nameof(OffsetY), typeof(double), typeof(FadeInBehavior), 22d);

    public uint Delay
    {
        get => (uint)GetValue(DelayProperty);
        set => SetValue(DelayProperty, value);
    }

    public uint Duration
    {
        get => (uint)GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    public double OffsetY
    {
        get => (double)GetValue(OffsetYProperty);
        set => SetValue(OffsetYProperty, value);
    }

    private VisualElement? _target;
    private bool _played;

    protected override void OnAttachedTo(VisualElement bindable)
    {
        base.OnAttachedTo(bindable);
        _target = bindable;
        bindable.Opacity = 0;
        bindable.TranslationY = OffsetY;
        bindable.Loaded += OnLoaded;
    }

    protected override void OnDetachingFrom(VisualElement bindable)
    {
        base.OnDetachingFrom(bindable);
        bindable.Loaded -= OnLoaded;
        AbortAnimations(bindable);
        _target = null;
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        if (_played) return;
        _played = true;
        Schedule();
    }

    private void Schedule()
    {
        var target = _target;
        if (target is null) return;

        target.Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(Delay), () =>
        {
            Play(target, Duration, OffsetY);
        });
    }

    internal static void Play(VisualElement target, uint duration, double offsetY)
    {
        try
        {
            if (target.Handler is null) return;
            target.Opacity = 0;
            target.TranslationY = offsetY;

            var fade = new Animation(v => target.Opacity = v, 0, 1, Easing.CubicOut);
            var slide = new Animation(v => target.TranslationY = v, offsetY, 0, Easing.CubicOut);
            var combined = new Animation { { 0, 1, fade }, { 0, 1, slide } };
            combined.Commit(target, $"__fade_in_{target.GetHashCode()}", 16, duration);
        }
        catch
        {
        }
    }

    private static void AbortAnimations(VisualElement target)
    {
        try
        {
            target.AbortAnimation($"__fade_in_{target.GetHashCode()}");
        }
        catch
        {
        }
    }

    /// <summary>
    /// Public one-shot helper for code-behind staggered entrances.
    /// </summary>
    public static void PlayStaggered(VisualElement target, uint duration = 380, uint delay = 0, double offsetY = 22)
    {
        target.Opacity = 0;
        target.TranslationY = offsetY;
        target.Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(delay), () =>
        {
            Play(target, duration, offsetY);
        });
    }
}
