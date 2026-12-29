# Deep Space / Liquid Obsidian — .NET MAUI UI Shell

A dark-mode, depth-layered .NET MAUI UI shell built with **SkiaSharp**, **CommunityToolkit.Mvvm**, and **CommunityToolkit.Maui** using compiled bindings and reusable controls.

## Project Structure

- `Resources/Styles/Colors.xaml` — Complete color palette and `SolidColorBrush` tokens.
- `Resources/Styles/Effects.xaml` — Gradients (`AccentGradient`, specular strokes) and dual-layer shadows (`RaisedShadow`, `RaisedHighlightShadow`, `GlowShadow`).
- `Resources/Styles/Styles.xaml` — Spacing/radius/type tokens plus implicit and typography styles.
- `Controls/` — Reusable components (`DepthBackground`, `GlassCard`, `NeonButton`, `GhostButton`, `StatusPill`).
- `ViewModels/MainViewModel.cs` — Sample MVVM ViewModel with observable state, validation, and placeholder commands.
- `Views/MainPage.xaml(.cs)` — Responsive layout (`max-width: 480`) with safe-area support and staggered entrance cascade.

## Plugging Real Logic into `MainViewModel`

1. **Define a service interface** (for example `Services/IActionService.cs`):
   ```csharp
   public interface IActionService
   {
       Task ExecuteAsync(string input, IProgress<string> progress, CancellationToken ct);
   }
   ```
2. **Register the service in `MauiProgram.cs`**:
   ```csharp
   builder.Services.AddSingleton<IActionService, ActionService>();
   ```
3. **Inject it into `MainViewModel`**:
   ```csharp
   private readonly IActionService _actionService;

   public MainViewModel(IActionService actionService)
   {
       _actionService = actionService;
   }
   ```
4. **Replace the placeholder delay inside `StartAsync()`**:
   - Keep `TryValidateInput(...)` and `_activeCts` handling intact.
   - Pass an `IProgress<string>` callback into `_actionService.ExecuteAsync(...)` to update `StatusText` on the UI thread while running.
   - Update `Status` (`StatusKind.Busy`, `StatusKind.Success`, `StatusKind.Error`) and `ErrorMessage` inside the `try / catch / finally` block.
