namespace MotoMinder.Behaviors;

/// <summary>
/// Sweeps a <see cref="VisualElement"/> horizontally across its container.
/// Uses <see cref="Animation.Commit"/> plus a repeat callback so the loop is
/// pumped by MAUI's animation ticker and dies cleanly when the handler
/// disappears.
/// </summary>
public class ShineSweepBehavior : Behavior<VisualElement>
{
    public static readonly BindableProperty StartXProperty =
        BindableProperty.Create(nameof(StartX), typeof(double), typeof(ShineSweepBehavior), -220d);

    public static readonly BindableProperty EndXProperty =
        BindableProperty.Create(nameof(EndX), typeof(double), typeof(ShineSweepBehavior), 520d);

    public static readonly BindableProperty DurationProperty =
        BindableProperty.Create(nameof(Duration), typeof(uint), typeof(ShineSweepBehavior), 1800u);

    /// <summary>
    /// The pause portion of the cycle is expressed as a fraction of the full
    /// cycle (0..1). The visible sweep runs during the remaining fraction.
    /// </summary>
    public static readonly BindableProperty RestFractionProperty =
        BindableProperty.Create(nameof(RestFraction), typeof(double), typeof(ShineSweepBehavior), 0.65);

    public double StartX
    {
        get => (double)GetValue(StartXProperty);
        set => SetValue(StartXProperty, value);
    }

    public double EndX
    {
        get => (double)GetValue(EndXProperty);
        set => SetValue(EndXProperty, value);
    }

    public uint Duration
    {
        get => (uint)GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    public double RestFraction
    {
        get => (double)GetValue(RestFractionProperty);
        set => SetValue(RestFractionProperty, value);
    }

    private VisualElement? _target;
    private string _key = string.Empty;

    protected override void OnAttachedTo(VisualElement bindable)
    {
        base.OnAttachedTo(bindable);
        _target = bindable;
        _key = $"__shine_{bindable.GetHashCode()}";
        bindable.TranslationX = StartX;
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

            var rest = Math.Clamp(RestFraction, 0.0, 0.95);
            var sweepStart = rest;

            var reset = new Animation(v => target.TranslationX = v, StartX, StartX);
            var sweep = new Animation(v => target.TranslationX = v, StartX, EndX, Easing.CubicInOut);

            var totalMs = (uint)Math.Max(Duration, 100) + (uint)(Duration / (1 - rest) * rest);
            if (totalMs == 0) totalMs = Duration;

            var loop = new Animation
            {
                { 0.0, sweepStart, reset },
                { sweepStart, 1.0, sweep }
            };

            loop.Commit(target, _key, 16, totalMs,
                repeat: () => _target is not null && _target.Handler is not null);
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
