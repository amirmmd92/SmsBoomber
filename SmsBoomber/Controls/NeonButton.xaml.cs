using System.Windows.Input;

namespace SmsBoomber.Controls;

public partial class NeonButton : ContentView
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text),
        typeof(string),
        typeof(NeonButton),
        string.Empty);

    public static readonly BindableProperty BusyTextProperty = BindableProperty.Create(
        nameof(BusyText),
        typeof(string),
        typeof(NeonButton),
        "Working…");

    public static readonly BindableProperty CommandProperty = BindableProperty.Create(
        nameof(Command),
        typeof(ICommand),
        typeof(NeonButton),
        null,
        propertyChanged: OnCommandChanged);

    public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(
        nameof(CommandParameter),
        typeof(object),
        typeof(NeonButton),
        null,
        propertyChanged: (bindable, _, _) => ((NeonButton)bindable).UpdateVisualState());

    public static readonly BindableProperty IsBusyProperty = BindableProperty.Create(
        nameof(IsBusy),
        typeof(bool),
        typeof(NeonButton),
        false,
        propertyChanged: (bindable, _, _) => ((NeonButton)bindable).UpdateVisualState());

    public static readonly BindableProperty GradientStartProperty = BindableProperty.Create(
        nameof(GradientStart),
        typeof(Color),
        typeof(NeonButton),
        Color.FromArgb("#FF2E63"),
        propertyChanged: (bindable, _, _) => ((NeonButton)bindable).UpdateBrushAndGlow());

    public static readonly BindableProperty GradientEndProperty = BindableProperty.Create(
        nameof(GradientEnd),
        typeof(Color),
        typeof(NeonButton),
        Color.FromArgb("#FF9A3C"),
        propertyChanged: (bindable, _, _) => ((NeonButton)bindable).UpdateBrushAndGlow());

    public static readonly BindableProperty GlowColorProperty = BindableProperty.Create(
        nameof(GlowColor),
        typeof(Color),
        typeof(NeonButton),
        Color.FromArgb("#66FF2E63"),
        propertyChanged: (bindable, _, _) => ((NeonButton)bindable).UpdateBrushAndGlow());

    private const string GlowAnimName = "NeonGlowRadiusAnim";
    private bool _isPressed;
    private EventHandler? _canExecuteHandler;

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public string BusyText
    {
        get => (string)GetValue(BusyTextProperty);
        set => SetValue(BusyTextProperty, value);
    }

    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    public bool IsBusy
    {
        get => (bool)GetValue(IsBusyProperty);
        set => SetValue(IsBusyProperty, value);
    }

    public Color GradientStart
    {
        get => (Color)GetValue(GradientStartProperty);
        set => SetValue(GradientStartProperty, value);
    }

    public Color GradientEnd
    {
        get => (Color)GetValue(GradientEndProperty);
        set => SetValue(GradientEndProperty, value);
    }

    public Color GlowColor
    {
        get => (Color)GetValue(GlowColorProperty);
        set => SetValue(GlowColorProperty, value);
    }

    public NeonButton()
    {
        InitializeComponent();
        UpdateBrushAndGlow();
        UpdateVisualState();
    }

    private bool EffectivelyEnabled =>
        IsEnabled && (Command is null || Command.CanExecute(CommandParameter));

    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
        if (propertyName == nameof(IsEnabled))
        {
            UpdateVisualState();
        }
    }

    private static void OnCommandChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var button = (NeonButton)bindable;
        if (oldValue is ICommand oldCmd && button._canExecuteHandler is not null)
        {
            oldCmd.CanExecuteChanged -= button._canExecuteHandler;
        }

        if (newValue is ICommand newCmd)
        {
            button._canExecuteHandler = (_, _) => MainThread.BeginInvokeOnMainThread(button.UpdateVisualState);
            newCmd.CanExecuteChanged += button._canExecuteHandler;
        }

        button.UpdateVisualState();
    }

    private void UpdateVisualState()
    {
        if (IsBusy)
        {
            VisualStateManager.GoToState(this, "Busy");
        }
        else if (!EffectivelyEnabled)
        {
            VisualStateManager.GoToState(this, "Disabled");
        }
        else if (_isPressed)
        {
            VisualStateManager.GoToState(this, "Pressed");
        }
        else
        {
            VisualStateManager.GoToState(this, "Normal");
        }

        UpdateBrushAndGlow();
    }

    private void UpdateBrushAndGlow()
    {
        if (!EffectivelyEnabled && !IsBusy)
        {
            var flatColor = Application.Current?.Resources.TryGetValue("SurfaceDisabled", out var res) == true
                && res is Color c
                ? c
                : Color.FromArgb("#2A2D36");

            SurfaceBorder.Background = new SolidColorBrush(flatColor);
            SurfaceBorder.StrokeThickness = 0;
            OuterGlowShadow.Opacity = 0f;
            return;
        }

        SurfaceBorder.Background = new LinearGradientBrush(
            new GradientStopCollection
            {
                new GradientStop(GradientStart, 0.0f),
                new GradientStop(GradientEnd, 1.0f)
            },
            new Point(0, 0),
            new Point(1, 1));

        SurfaceBorder.StrokeThickness = 1.5;
        OuterGlowShadow.Brush = new SolidColorBrush(GlowColor);
        OuterGlowShadow.Opacity = _isPressed ? 0.72f : 0.95f;
    }

    private void OnPointerPressed(object? sender, PointerEventArgs e)
    {
        if (!EffectivelyEnabled || IsBusy)
        {
            return;
        }

        _isPressed = true;
        UpdateVisualState();
        AnimatePress();
    }

    private void OnPointerReleased(object? sender, PointerEventArgs e)
    {
        if (!_isPressed)
        {
            return;
        }

        _isPressed = false;
        UpdateVisualState();
        AnimateRelease();
    }

    private void OnPointerExited(object? sender, PointerEventArgs e)
    {
        if (!_isPressed)
        {
            return;
        }

        _isPressed = false;
        UpdateVisualState();
        AnimateRelease();
    }

    private async void OnTapped(object? sender, TappedEventArgs e)
    {
        if (!EffectivelyEnabled || IsBusy)
        {
            return;
        }

        // Android touch taps don't always fire PointerPressed/Released in order; ensure feedback plays.
        if (!_isPressed)
        {
            AnimatePress();
            await Task.Delay(90);
            AnimateRelease();
        }

        if (Command?.CanExecute(CommandParameter) == true)
        {
            Command.Execute(CommandParameter);
        }
    }

    private void AnimatePress()
    {
        this.AbortAnimation(GlowAnimName);
        _ = this.ScaleTo(0.97, 90, Easing.CubicOut);
        new Animation(v => OuterGlowShadow.Radius = (float)v, 32, 16)
            .Commit(this, GlowAnimName, length: 90, easing: Easing.CubicOut);
    }

    private void AnimateRelease()
    {
        this.AbortAnimation(GlowAnimName);
        _ = this.ScaleTo(1.0, 200, Easing.SpringOut);
        new Animation(v => OuterGlowShadow.Radius = (float)v, OuterGlowShadow.Radius, 24)
            .Commit(this, GlowAnimName, length: 200, easing: Easing.SpringOut);
    }
}
