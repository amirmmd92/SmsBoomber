using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmsBoomber.Models;
using SmsBoomber.Services;

namespace SmsBoomber.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ILocalEndpointService _endpointService;
    private CancellationTokenSource? _activeCts;

    [ObservableProperty]
    private string _headerStatusText = "SYSTEM READY";

    [ObservableProperty]
    private string _heroTitle = "Enter your number below.";

    [ObservableProperty]
    private string _heroSubtitle = "Provide a 10 to 15 digit identifier to begin.";

    [ObservableProperty]
    private string _inputPlaceholder = "0000 000 0000";

    [ObservableProperty]
    private string _primaryActionText = "Start";

    [ObservableProperty]
    private string _busyActionText = "Working…";

    [ObservableProperty]
    private string _secondaryActionText = "Cancel";

    [ObservableProperty]
    private string _inputText = string.Empty;

    [ObservableProperty]
    private string _statusText = "READY";

    [ObservableProperty]
    private StatusKind _status = StatusKind.Idle;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? _errorMessage;

    [ObservableProperty]
    private string _footerText = "github.com/amirmmd92";

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public MainViewModel(ILocalEndpointService endpointService)
    {
        _endpointService = endpointService;
    }

    partial void OnInputTextChanged(string value)
    {
        if (HasError)
        {
            ErrorMessage = null;
            if (!IsBusy)
            {
                Status = StatusKind.Idle;
                StatusText = "READY";
            }
        }
    }

    public void CancelIfRunning()
    {
        if (IsBusy)
        {
            _activeCts?.Cancel();
        }
    }

    [RelayCommand]
    private async Task StartAsync()
    {
        if (IsBusy)
        {
            return;
        }

        if (!TryValidateInput(InputText, out var validationError))
        {
            ErrorMessage = validationError;
            Status = StatusKind.Error;
            StatusText = "INVALID INPUT";
            return;
        }

        if (_endpointService.Endpoints.Count == 0)
        {
            ErrorMessage = "No endpoints are currently configured.";
            Status = StatusKind.Idle;
            StatusText = "NO ENDPOINTS";
            return;
        }

        ErrorMessage = null;
        IsBusy = true;
        BusyActionText = "Working 0…";
        Status = StatusKind.Busy;
        StatusText = "SENDING...";

        _activeCts?.Dispose();
        _activeCts = new CancellationTokenSource();

        var progress = new Progress<BatchProgress>(report =>
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                BusyActionText = $"Working {report.CompletedCount}…";
                StatusText = $"{report.CompletedCount}/{report.TotalCount} SENT";
            });
        });

        try
        {
            var summary = await _endpointService.SendBatchAsync(
                InputText.Trim(),
                progress,
                _activeCts.Token);

            if (summary.SucceededCount > 0)
            {
                Status = StatusKind.Success;
                StatusText = $"{summary.SucceededCount}/{summary.TotalCount} OK";
            }
            else
            {
                Status = StatusKind.Error;
                StatusText = $"0/{summary.TotalCount} FAILED";
                ErrorMessage = "No local endpoints responded with success.";
            }
        }
        catch (OperationCanceledException)
        {
            Status = StatusKind.Idle;
            StatusText = "CANCELLED";
        }
        catch (Exception ex)
        {
            Status = StatusKind.Error;
            StatusText = "REQUEST ERROR";
            ErrorMessage = ex.Message;
            Debug.WriteLine($"Batch execution error: {ex}");
        }
        finally
        {
            IsBusy = false;
            BusyActionText = "Working…";
        }
    }

    [RelayCommand]
    private async Task StopAsync()
    {
        if (IsBusy && _activeCts is not null)
        {
            _activeCts.Cancel();
            await Task.Yield();
            return;
        }

        InputText = string.Empty;
        ErrorMessage = null;
        Status = StatusKind.Idle;
        StatusText = "READY";
    }

    private static bool TryValidateInput(string? rawInput, out string? error)
    {
        var trimmed = rawInput?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(trimmed))
        {
            error = "Please enter an identifier.";
            return false;
        }

        if (trimmed.Length < 10 || trimmed.Length > 15 || !trimmed.All(char.IsDigit))
        {
            error = "Enter between 10 and 15 digits.";
            return false;
        }

        error = null;
        return true;
    }
}
