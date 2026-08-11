namespace MotoMinder.Behaviors;

/// <summary>
/// Continuously fades a <see cref="VisualElement"/> between two opacity levels.
/// Uses <see cref="Animation"/> with <see cref="Animation.Commit"/>'s built-in
/// repeat callback (<c>repeat</c> parameter) instead of Task-based FadeTo, so
/// the loop lives entirely inside the MAUI animation pump and can't leak past
/// Handler teardown on WinUI.
/// </summary>
public class PulseBehavior : Behavior<VisualElement>
{
    public static readonly BindableProperty MinOpacityProperty =
        BindableProperty.Create(nameof(MinOpacity), typeof(double), typeof(PulseBehavior), 0.55);

    public static readonly BindableProperty MaxOpacityProperty =
        BindableProperty.Create(nameof(MaxOpacity), typeof(double), typeof(PulseBehavior), 1.0);

    public static readonly BindableProperty DurationProperty =
        BindableProperty.Create(nameof(Duration), typeof(uint), typeof(PulseBehavior), 1400u);

    public double MinOpacity
    {
        get => (double)GetValue(MinOpacityProperty);
        set => SetValue(MinOpacityProperty, value);
    }

    public double MaxOpacity
    {
        get => (double)GetValue(MaxOpacityProperty);
        set => SetValue(MaxOpacityProperty, value);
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
        _key = $"__pulse_{bindable.GetHashCode()}";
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

            var fadeDown = new Animation(v => target.Opacity = v, MaxOpacity, MinOpacity, Easing.SinInOut);
            var fadeUp = new Animation(v => target.Opacity = v, MinOpacity, MaxOpacity, Easing.SinInOut);
            var loop = new Animation
            {
                { 0.0, 0.5, fadeDown },
                { 0.5, 1.0, fadeUp }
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
