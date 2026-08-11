namespace MotoMinder.Behaviors;

/// <summary>
/// Animates a numeric readout on a <see cref="Label"/> from 0 (or the previous
/// value) up to the current bound value. Attach to a <c>Label</c> whose
/// <see cref="Label.Text"/> comes from a bindable integer / long numeric.
/// The label's own <c>Text</c> binding should still be present — this behavior
/// just overrides it while animating.
/// </summary>
public class CountUpBehavior : Behavior<Label>
{
    public static readonly BindableProperty TargetProperty =
        BindableProperty.Create(
            nameof(Target),
            typeof(int),
            typeof(CountUpBehavior),
            0,
            propertyChanged: OnTargetChanged);

    public static readonly BindableProperty DurationProperty =
        BindableProperty.Create(nameof(Duration), typeof(uint), typeof(CountUpBehavior), 900u);

    public static readonly BindableProperty DelayProperty =
        BindableProperty.Create(nameof(Delay), typeof(uint), typeof(CountUpBehavior), 0u);

    public int Target
    {
        get => (int)GetValue(TargetProperty);
        set => SetValue(TargetProperty, value);
    }

    public uint Duration
    {
        get => (uint)GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    public uint Delay
    {
        get => (uint)GetValue(DelayProperty);
        set => SetValue(DelayProperty, value);
    }

    private Label? _label;
    private CancellationTokenSource? _cts;

    protected override void OnAttachedTo(Label bindable)
    {
        base.OnAttachedTo(bindable);
        _label = bindable;
        bindable.BindingContextChanged += OnBindingContextChanged;
        BindingContext = bindable.BindingContext;
        bindable.Loaded += OnLoaded;
    }

    protected override void OnDetachingFrom(Label bindable)
    {
        base.OnDetachingFrom(bindable);
        bindable.BindingContextChanged -= OnBindingContextChanged;
        bindable.Loaded -= OnLoaded;
        Cancel();
        _label = null;
    }

    private void OnBindingContextChanged(object? sender, EventArgs e)
    {
        if (_label is not null)
            BindingContext = _label.BindingContext;
    }

    private void OnLoaded(object? sender, EventArgs e) => Play();

    private static void OnTargetChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is CountUpBehavior b)
            b.Play();
    }

    private void Cancel()
    {
        try
        {
            _cts?.Cancel();
        }
        catch
        {
        }
        _cts = null;
    }

    private void Play()
    {
        Cancel();
        _cts = new CancellationTokenSource();
        _ = RunAsync(_cts.Token);
    }

    private async Task RunAsync(CancellationToken token)
    {
        try
        {
            var target = Target;
            var label = _label;
            if (label is null) return;

            if (target <= 0)
            {
                label.Text = "0";
                return;
            }

            if (Delay > 0)
                await Task.Delay((int)Delay, token);

            var duration = (int)Math.Max(120, Duration);
            var steps = Math.Min(target, 42);
            if (steps <= 0) steps = 1;
            var perStep = Math.Max(20, duration / steps);

            for (var i = 1; i <= steps; i++)
            {
                if (token.IsCancellationRequested) return;
                if (label.Handler is null) return;
                var progress = i / (double)steps;
                var eased = 1 - Math.Pow(1 - progress, 3);
                var value = (int)Math.Round(target * eased);
                label.Text = value.ToString();
                await Task.Delay(perStep, token);
            }

            if (label.Handler is not null)
                label.Text = target.ToString();
        }
        catch
        {
        }
    }
}
