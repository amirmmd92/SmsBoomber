using Microsoft.Maui.Controls.Shapes;

namespace SmsBoomber.Controls;

public partial class GlassCard : ContentView
{
    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius),
        typeof(double),
        typeof(GlassCard),
        18.0,
        propertyChanged: (bindable, _, newValue) =>
        {
            ((GlassCard)bindable).UpdateCornerRadius((double)newValue);
        });

    public new static readonly BindableProperty PaddingProperty = BindableProperty.Create(
        nameof(Padding),
        typeof(Thickness),
        typeof(GlassCard),
        new Thickness(4),
        propertyChanged: (bindable, _, newValue) =>
        {
            var card = (GlassCard)bindable;
            if (card._innerGlassLayer is not null)
            {
                card._innerGlassLayer.Padding = (Thickness)newValue;
            }
        });

    public static readonly BindableProperty HasGlowProperty = BindableProperty.Create(
        nameof(HasGlow),
        typeof(bool),
        typeof(GlassCard),
        false,
        propertyChanged: (bindable, _, _) => ((GlassCard)bindable).UpdateSurfaceState());

    public static readonly BindableProperty GlowColorProperty = BindableProperty.Create(
        nameof(GlowColor),
        typeof(Color),
        typeof(GlassCard),
        Color.FromArgb("#66FF2E63"),
        propertyChanged: (bindable, _, _) => ((GlassCard)bindable).UpdateSurfaceState());

    public static readonly BindableProperty IsErrorProperty = BindableProperty.Create(
        nameof(IsError),
        typeof(bool),
        typeof(GlassCard),
        false,
        propertyChanged: OnIsErrorChanged);

    private const string FocusAnimName = "GlassCardFocusAnim";
    private const string ShakeAnimName = "GlassCardShakeAnim";

    private Border? _outerShadowLayer;
    private Border? _innerGlassLayer;
    private RoundRectangle? _outerRoundRect;
    private RoundRectangle? _innerRoundRect;

    public double CornerRadius
    {
        get => (double)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    public new Thickness Padding
    {
        get => (Thickness)GetValue(PaddingProperty);
        set => SetValue(PaddingProperty, value);
    }

    public bool HasGlow
    {
        get => (bool)GetValue(HasGlowProperty);
        set => SetValue(HasGlowProperty, value);
    }

    public Color GlowColor
    {
        get => (Color)GetValue(GlowColorProperty);
        set => SetValue(GlowColorProperty, value);
    }

    public bool IsError
    {
        get => (bool)GetValue(IsErrorProperty);
        set => SetValue(IsErrorProperty, value);
    }

    public GlassCard()
    {
        InitializeComponent();
        base.Padding = Thickness.Zero;
    }

    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _outerShadowLayer = GetTemplateChild("OuterShadowLayer") as Border;
        _innerGlassLayer = GetTemplateChild("InnerGlassLayer") as Border;
        _outerRoundRect = GetTemplateChild("OuterRoundRect") as RoundRectangle;
        _innerRoundRect = GetTemplateChild("InnerRoundRect") as RoundRectangle;

        if (_innerGlassLayer is not null)
        {
            _innerGlassLayer.Padding = Padding;
        }

        UpdateCornerRadius(CornerRadius);
        UpdateSurfaceState();
    }

    private void UpdateCornerRadius(double radius)
    {
        if (_outerRoundRect is null || _innerRoundRect is null)
        {
            return;
        }

        var cr = new CornerRadius(radius);
        _outerRoundRect.CornerRadius = cr;
        _innerRoundRect.CornerRadius = cr;
    }

    private static void OnIsErrorChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var card = (GlassCard)bindable;
        card.UpdateSurfaceState();
        if (newValue is true)
        {
            _ = card.PlayErrorShakeAsync();
        }
    }

    private void UpdateSurfaceState()
    {
        if (_innerGlassLayer is null || _outerShadowLayer is null)
        {
            return;
        }

        this.AbortAnimation(FocusAnimName);

        if (IsError)
        {
            var danger = GetThemeColor("Danger", Color.FromArgb("#FF4D6D"));
            _innerGlassLayer.Stroke = new SolidColorBrush(danger);
            _innerGlassLayer.StrokeThickness = 1.5;
            _outerShadowLayer.Shadow = new Shadow
            {
                Brush = new SolidColorBrush(danger.WithAlpha(0.4f)),
                Offset = new Point(0, 0),
                Radius = 20,
                Opacity = 0.85f
            };
            return;
        }

        if (HasGlow)
        {
            var accentStart = GetThemeColor("AccentStart", Color.FromArgb("#FF2E63"));
            _innerGlassLayer.Stroke = new SolidColorBrush(accentStart);
            _outerShadowLayer.Shadow = new Shadow
            {
                Brush = new SolidColorBrush(GlowColor),
                Offset = new Point(0, 0),
                Radius = 24,
                Opacity = 0.95f
            };

            double startThickness = _innerGlassLayer.StrokeThickness;
            var anim = new Animation(v => _innerGlassLayer.StrokeThickness = v, startThickness, 1.5);
            anim.Commit(this, FocusAnimName, length: 180, easing: Easing.CubicOut);
        }
        else
        {
            if (Application.Current?.Resources.TryGetValue("CardSpecularStroke", out var strokeRes) == true
                && strokeRes is Brush specularBrush)
            {
                _innerGlassLayer.Stroke = specularBrush;
            }

            if (Application.Current?.Resources.TryGetValue("RaisedShadow", out var shadowRes) == true
                && shadowRes is Shadow raisedShadow)
            {
                _outerShadowLayer.Shadow = raisedShadow;
            }

            double startThickness = _innerGlassLayer.StrokeThickness;
            var anim = new Animation(v => _innerGlassLayer.StrokeThickness = v, startThickness, 1.0);
            anim.Commit(this, FocusAnimName, length: 180, easing: Easing.CubicOut);
        }
    }

    public async Task PlayErrorShakeAsync()
    {
        this.AbortAnimation(ShakeAnimName);
        TranslationX = 0;

        const uint legMs = 60;
        for (int i = 0; i < 3; i++)
        {
            await this.TranslateTo(-6, 0, legMs, Easing.CubicOut);
            await this.TranslateTo(6, 0, legMs, Easing.CubicOut);
        }

        await this.TranslateTo(0, 0, legMs, Easing.CubicOut);
    }

    private static Color GetThemeColor(string key, Color fallback)
    {
        if (Application.Current?.Resources.TryGetValue(key, out var res) == true && res is Color color)
        {
            return color;
        }

        return fallback;
    }
}
