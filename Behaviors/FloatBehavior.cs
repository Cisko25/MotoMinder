namespace MotoMinder.Behaviors;

/// <summary>
/// Gently oscillates a <see cref="VisualElement"/> on the Y axis. Uses
/// <see cref="Animation.Commit"/> with a repeat callback so the loop is
/// managed entirely by MAUI's animation ticker and cannot outlive the handler.
/// </summary>
public class FloatBehavior : Behavior<VisualElement>
{
    public static readonly BindableProperty AmplitudeProperty =
        BindableProperty.Create(nameof(Amplitude), typeof(double), typeof(FloatBehavior), 6d);

    public static readonly BindableProperty DurationProperty =
        BindableProperty.Create(nameof(Duration), typeof(uint), typeof(FloatBehavior), 2600u);

    public double Amplitude
    {
        get => (double)GetValue(AmplitudeProperty);
        set => SetValue(AmplitudeProperty, value);
    }

    public uint Duration
    {
        get => (uint)GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    private VisualElement? _target;
    private string _key = string.Empty;

    protected override void OnAttachedTo(VisualElement bindable)
    {
        base.OnAttachedTo(bindable);
        _target = bindable;
        _key = $"__float_{bindable.GetHashCode()}";
        bindable.Loaded += OnLoaded;
        bindable.Unloaded += OnUnloaded;
    }

    protected override void OnDetachingFrom(VisualElement bindable)
    {
        base.OnDetachingFrom(bindable);
        bindable.Loaded -= OnLoaded;
        bindable.Unloaded -= OnUnloaded;
        Stop(bindable);
        _target = null;
    }

    private void OnLoaded(object? sender, EventArgs e) => Start();

    private void OnUnloaded(object? sender, EventArgs e)
    {
        if (_target is not null) Stop(_target);
    }

    private void Start()
    {
        var target = _target;
        if (target is null || target.Handler is null) return;

        try
        {
            target.AbortAnimation(_key);
            var up = new Animation(v => target.TranslationY = v, 0, -Amplitude, Easing.SinInOut);
            var down = new Animation(v => target.TranslationY = v, -Amplitude, Amplitude, Easing.SinInOut);
            var back = new Animation(v => target.TranslationY = v, Amplitude, 0, Easing.SinInOut);

            var loop = new Animation
            {
                { 0.0, 0.25, up },
                { 0.25, 0.75, down },
                { 0.75, 1.0, back }
            };

            loop.Commit(target, _key, 16, Duration, repeat: () => _target is not null && _target.Handler is not null);
        }
        catch
        {
        }
    }

    private void Stop(VisualElement target)
    {
        try
        {
            target.AbortAnimation(_key);
        }
        catch
        {
        }
    }
}
