using SmsBoomber.ViewModels;

namespace SmsBoomber.Views;

public partial class MainPage : ContentPage
{
    private bool _hasAnimatedEntrance;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        PrepareEntranceBlocks();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        AmbientBackground.SetPageActive(true);
        HeaderStatusPill.Resume();
        BottomStatusPill.Resume();

        if (!_hasAnimatedEntrance)
        {
            _hasAnimatedEntrance = true;
            _ = PlayEntranceCascadeAsync();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (BindingContext is MainViewModel vm)
        {
            vm.CancelIfRunning();
        }
        AmbientBackground.SetPageActive(false);
        HeaderStatusPill.Pause();
        BottomStatusPill.Pause();
    }

    private void OnInputFocused(object? sender, FocusEventArgs e)
    {
        InputCard.HasGlow = true;
    }

    private void OnInputUnfocused(object? sender, FocusEventArgs e)
    {
        InputCard.HasGlow = false;
    }

    private void PrepareEntranceBlocks()
    {
        foreach (var block in GetCascadeBlocks())
        {
            block.Opacity = 0;
            block.TranslationY = 24;
        }
    }

    private async Task PlayEntranceCascadeAsync()
    {
        var blocks = GetCascadeBlocks();
        var tasks = new List<Task>(blocks.Length);

        for (int i = 0; i < blocks.Length; i++)
        {
            var block = blocks[i];
            int delayMs = i * 60;
            tasks.Add(AnimateBlockAsync(block, delayMs));
        }

        await Task.WhenAll(tasks);
    }

    private static async Task AnimateBlockAsync(VisualElement block, int delayMs)
    {
        if (delayMs > 0)
        {
            await Task.Delay(delayMs);
        }

        await Task.WhenAll(
            block.FadeTo(1, 350, Easing.CubicOut),
            block.TranslateTo(0, 0, 350, Easing.CubicOut));
    }

    private VisualElement[] GetCascadeBlocks() =>
    [
        HeaderBlock,
        InputBlock,
        PrimaryActionBlock,
        SecondaryActionBlock,
        StatusBlock,
        FooterBlock
    ];
}
