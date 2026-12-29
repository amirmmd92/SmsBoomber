using SmsBoomber.Models;

namespace SmsBoomber.Controls;

public partial class StatusPill : ContentView
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text),
        typeof(string),
        typeof(StatusPill),
        "READY",
        BindingMode.TwoWay,
        propertyChanged: OnTextChanged);

    public static readonly BindableProperty StatusProperty = BindableProperty.Create(
        nameof(Status),
        typeof(StatusKind),
        typeof(StatusPill),
        StatusKind.Idle,
        propertyChanged: (bindable, _, _) => ((StatusPill)bindable).UpdateDotColor());

    public static readonly BindableProperty IsPulsingProperty = BindableProperty.Create(
        nameof(IsPulsing),
        typeof(bool),
        typeof(StatusPill),
        true,
        propertyChanged: (bindable, _, _) => ((StatusPill)bindable).UpdatePulseLoop());

    private const string PulseAnimName = "StatusDotPulseAnim";
    private const string TextSwapAnimName = "StatusTextSwapAnim";
    private bool _isPageActive = true;

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public StatusKind Status
    {
        get => (StatusKind)GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    public bool IsPulsing
    {
        get => (bool)GetValue(IsPulsingProperty);
        set => SetValue(IsPulsingProperty, value);
    }

    public StatusPill()
    {
        InitializeComponent();
        UpdateDotColor();
        UpdatePulseLoop();
    }

    public void Pause()
    {
        _isPageActive = false;
        UpdatePulseLoop();
    }

    public void Resume()
    {
        _isPageActive = true;
        UpdatePulseLoop();
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        if (Handler is null)
        {
            StopPulse();
        }
        else
        {
            UpdatePulseLoop();
        }
    }

    private static void OnTextChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (Equals(oldValue, newValue))
        {
            return;
        }

        ((StatusPill)bindable).AnimateTextSwap();
    }

    private void AnimateTextSwap()
    {
        StatusLabel.AbortAnimation(TextSwapAnimName);
        StatusLabel.Opacity = 0;
        StatusLabel.TranslationY = 8;

        var anim = new Animation
        {
            { 0, 1, new Animation(v => StatusLabel.Opacity = v, 0, 1, Easing.CubicOut) },
            { 0, 1, new Animation(v => StatusLabel.TranslationY = v, 8, 0, Easing.CubicOut) }
        };
        anim.Commit(StatusLabel, TextSwapAnimName, length: 200);
    }

    private void UpdateDotColor()
    {
        string key = Status switch
        {
            StatusKind.Busy => "AccentEnd",
            StatusKind.Success => "Success",
            StatusKind.Error => "Danger",
            _ => "TextMuted"
        };

        Color fallback = Status switch
        {
            StatusKind.Busy => Color.FromArgb("#FF9A3C"),
            StatusKind.Success => Color.FromArgb("#2EE59D"),
            StatusKind.Error => Color.FromArgb("#FF4D6D"),
            _ => Color.FromArgb("#6B7080")
        };

        if (Application.Current?.Resources.TryGetValue(key, out var res) == true && res is Color color)
        {
            StatusDot.BackgroundColor = color;
        }
        else
        {
            StatusDot.BackgroundColor = fallback;
        }
    }

    private void UpdatePulseLoop()
    {
        if (IsPulsing && _isPageActive && Handler is not null)
        {
            StartPulse();
        }
        else
        {
            StopPulse();
        }
    }

    private void StartPulse()
    {
        StatusDot.AbortAnimation(PulseAnimName);
        var pulse = new Animation
        {
            { 0.0, 0.5, new Animation(v => StatusDot.Opacity = v, 0.6, 1.0, Easing.SinInOut) },
            { 0.5, 1.0, new Animation(v => StatusDot.Opacity = v, 1.0, 0.6, Easing.SinInOut) }
        };
        pulse.Commit(StatusDot, PulseAnimName, length: 1200, repeat: () => IsPulsing && _isPageActive);
    }

    private void StopPulse()
    {
        StatusDot.AbortAnimation(PulseAnimName);
        StatusDot.Opacity = 1.0;
    }
}
