using System.Windows.Input;

namespace SmsBoomber.Controls;

public partial class GhostButton : ContentView
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text),
        typeof(string),
        typeof(GhostButton),
        string.Empty);

    public static readonly BindableProperty CommandProperty = BindableProperty.Create(
        nameof(Command),
        typeof(ICommand),
        typeof(GhostButton),
        null,
        propertyChanged: OnCommandChanged);

    public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(
        nameof(CommandParameter),
        typeof(object),
        typeof(GhostButton),
        null,
        propertyChanged: (bindable, _, _) => ((GhostButton)bindable).UpdateVisualState());

    public static readonly BindableProperty IsBusyProperty = BindableProperty.Create(
        nameof(IsBusy),
        typeof(bool),
        typeof(GhostButton),
        false,
        propertyChanged: (bindable, _, _) => ((GhostButton)bindable).UpdateVisualState());

    private EventHandler? _canExecuteHandler;

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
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

    public GhostButton()
    {
        InitializeComponent();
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
        var button = (GhostButton)bindable;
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
        else
        {
            VisualStateManager.GoToState(this, "Normal");
        }
    }

    private async void OnPointerPressed(object? sender, PointerEventArgs e)
    {
        if (!EffectivelyEnabled || IsBusy)
        {
            return;
        }

        await FlashAsync();
    }

    private void OnPointerReleased(object? sender, PointerEventArgs e)
    {
        _ = this.ScaleTo(1.0, 180, Easing.SpringOut);
        SurfaceBorder.BackgroundColor = Colors.Transparent;
    }

    private void OnPointerExited(object? sender, PointerEventArgs e)
    {
        _ = this.ScaleTo(1.0, 180, Easing.SpringOut);
        SurfaceBorder.BackgroundColor = Colors.Transparent;
    }

    private async void OnTapped(object? sender, TappedEventArgs e)
    {
        if (!EffectivelyEnabled || IsBusy)
        {
            return;
        }

        await FlashAsync();
        _ = this.ScaleTo(1.0, 180, Easing.SpringOut);

        if (Command?.CanExecute(CommandParameter) == true)
        {
            Command.Execute(CommandParameter);
        }
    }

    private async Task FlashAsync()
    {
        var glass = Application.Current?.Resources.TryGetValue("SurfaceGlass", out var res) == true
            && res is Color c
            ? c
            : Color.FromArgb("#20FFFFFF");

        SurfaceBorder.BackgroundColor = glass;
        await this.ScaleTo(0.98, 80, Easing.CubicOut);
        SurfaceBorder.BackgroundColor = Colors.Transparent;
    }
}
