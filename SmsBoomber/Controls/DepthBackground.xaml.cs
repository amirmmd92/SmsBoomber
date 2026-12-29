using System.Diagnostics;
using SkiaSharp;
using SkiaSharp.Views.Maui;

namespace SmsBoomber.Controls;

public partial class DepthBackground : ContentView
{
    public static readonly BindableProperty IntensityProperty = BindableProperty.Create(
        nameof(Intensity),
        typeof(double),
        typeof(DepthBackground),
        1.0,
        coerceValue: (_, value) => Math.Clamp((double)value, 0.0, 1.0),
        propertyChanged: (bindable, _, _) => ((DepthBackground)bindable).CanvasView.InvalidateSurface());

    public double Intensity
    {
        get => (double)GetValue(IntensityProperty);
        set => SetValue(IntensityProperty, value);
    }

    private const double LoopDurationSeconds = 20.0;
    private const double TargetFrameIntervalMs = 33.33; // 30fps cap keeps GPU overhead minimal on mobile.

    private static readonly SKColor BgDeepColor = SKColor.Parse("#0A0B0F");
    private static readonly SKColor CrimsonColor = SKColor.Parse("#FF2E63");
    private static readonly SKColor AmberColor = SKColor.Parse("#FF9A3C");
    private static readonly SKColor PurpleColor = SKColor.Parse("#5E2BFF");

    private readonly Stopwatch _clock = new();
    private readonly SKPaint _orbPaint = new() { IsAntialias = true, BlendMode = SKBlendMode.Plus };
    private readonly SKPaint _grainPaint = new();
    private SKShader? _grainShader;
    private IDispatcherTimer? _timer;
    private bool _isPageActive;

    public DepthBackground()
    {
        InitializeComponent();
        EnsureGrainShader();
    }

    public void SetPageActive(bool isActive)
    {
        _isPageActive = isActive;
        UpdateRenderLoopState();
    }

    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
        if (propertyName == nameof(IsVisible))
        {
            UpdateRenderLoopState();
        }
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        if (Handler is null)
        {
            StopRenderLoop();
        }
        else
        {
            UpdateRenderLoopState();
        }
    }

    // Pause rendering whenever the page is hidden or backgrounded so mobile battery/GPU stays idle.
    private void UpdateRenderLoopState()
    {
        if (_isPageActive && IsVisible && Handler is not null)
        {
            StartRenderLoop();
        }
        else
        {
            StopRenderLoop();
        }
    }

    private void StartRenderLoop()
    {
        if (_timer is null)
        {
            _timer = Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(TargetFrameIntervalMs);
            _timer.Tick += (_, _) => CanvasView.InvalidateSurface();
        }

        if (!_clock.IsRunning)
        {
            _clock.Start();
        }

        if (!_timer.IsRunning)
        {
            _timer.Start();
            CanvasView.InvalidateSurface();
        }
    }

    private void StopRenderLoop()
    {
        _timer?.Stop();
        _clock.Stop();
    }

    private void EnsureGrainShader()
    {
        if (_grainShader is not null)
        {
            return;
        }

        const int tileSize = 128;
        using var bitmap = new SKBitmap(tileSize, tileSize, SKColorType.Rgba8888, SKAlphaType.Premul);
        var rng = new Random(9204);
        var pixels = new SKColor[tileSize * tileSize];

        for (int i = 0; i < pixels.Length; i++)
        {
            byte lum = (byte)rng.Next(180, 255);
            byte alpha = (byte)(rng.Next(0, 256) < 128 ? 6 : 9); // ~3% subtle grain
            pixels[i] = new SKColor(lum, lum, lum, alpha);
        }

        bitmap.Pixels = pixels;
        _grainShader = SKShader.CreateBitmap(bitmap, SKShaderTileMode.Repeat, SKShaderTileMode.Repeat);
        _grainPaint.Shader = _grainShader;
    }

    private void OnPaintSurface(object? sender, SKPaintSurfaceEventArgs e)
    {
        var canvas = e.Surface.Canvas;
        var info = e.Info;
        canvas.Clear(BgDeepColor);

        if (info.Width <= 0 || info.Height <= 0 || Intensity <= 0.001)
        {
            return;
        }

        double phase = (_clock.Elapsed.TotalSeconds % LoopDurationSeconds) / LoopDurationSeconds * (Math.PI * 2.0);
        float minDim = Math.Min(info.Width, info.Height);

        DrawAmbientOrb(
            canvas,
            center: new SKPoint(
                info.Width * (0.28f + 0.14f * (float)Math.Cos(phase)),
                info.Height * (0.22f + 0.10f * (float)Math.Sin(phase * 1.0))),
            radius: minDim * 0.72f,
            color: CrimsonColor.WithAlpha((byte)(28 * Intensity))); // ~11%

        DrawAmbientOrb(
            canvas,
            center: new SKPoint(
                info.Width * (0.76f + 0.12f * (float)Math.Sin(phase + 1.9)),
                info.Height * (0.42f + 0.12f * (float)Math.Cos(phase + 1.1))),
            radius: minDim * 0.68f,
            color: AmberColor.WithAlpha((byte)(21 * Intensity))); // ~8%

        DrawAmbientOrb(
            canvas,
            center: new SKPoint(
                info.Width * (0.46f + 0.15f * (float)Math.Cos(phase + 3.8)),
                info.Height * (0.78f + 0.09f * (float)Math.Sin(phase + 2.6))),
            radius: minDim * 0.80f,
            color: PurpleColor.WithAlpha((byte)(24 * Intensity))); // ~9.5%

        canvas.DrawRect(0, 0, info.Width, info.Height, _grainPaint);
    }

    private void DrawAmbientOrb(SKCanvas canvas, SKPoint center, float radius, SKColor color)
    {
        using var shader = SKShader.CreateRadialGradient(
            center,
            radius,
            new[] { color, color.WithAlpha((byte)(color.Alpha / 3)), SKColors.Transparent },
            new[] { 0.0f, 0.48f, 1.0f },
            SKShaderTileMode.Clamp);

        _orbPaint.Shader = shader;
        canvas.DrawCircle(center, radius, _orbPaint);
        _orbPaint.Shader = null;
    }
}
