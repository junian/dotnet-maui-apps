using JunianDev.DotnetMauiApps.ViewModels;
using ZXing.Net.Maui;

namespace JunianDev.DotnetMauiApps.QrScanner.ViewModels;

public sealed class QrScannerViewModel : ObservableObject
{
    private bool _isScanning, _hasResult, _isBusy, _showSettings;
    private string _result = string.Empty, _resultType = string.Empty, _status = "Point your camera at a QR code to get started.", _actionText = string.Empty;
    private Uri? _actionUri;
    private bool _isActive;
    public bool IsScanning { get => _isScanning; private set { if (SetProperty(ref _isScanning, value)) OnPropertyChanged(nameof(CanStart)); } }
    public bool HasResult { get => _hasResult; private set { if (SetProperty(ref _hasResult, value)) OnPropertyChanged(nameof(StartText)); } }
    public bool ShowSettings { get => _showSettings; private set => SetProperty(ref _showSettings, value); }
    public bool HasAction => _actionUri is not null;
    public bool CanStart => !_isBusy && !IsScanning;
    public string StartText => HasResult ? "Scan another code" : "Start scanning";
    public string Result { get => _result; private set => SetProperty(ref _result, value); }
    public string ResultType { get => _resultType; private set => SetProperty(ref _resultType, value); }
    public string Status { get => _status; private set => SetProperty(ref _status, value); }
    public string ActionText { get => _actionText; private set => SetProperty(ref _actionText, value); }
    public AsyncCommand StartCommand { get; }
    public AsyncCommand CopyCommand { get; }
    public AsyncCommand OpenCommand { get; }
    public Command OpenSettingsCommand { get; }

    public QrScannerViewModel()
    {
        StartCommand = new AsyncCommand(StartAsync, () => CanStart);
        CopyCommand = new AsyncCommand(CopyAsync);
        OpenCommand = new AsyncCommand(OpenAsync);
        OpenSettingsCommand = new Command(AppInfo.ShowSettingsUI);
    }

    private async Task StartAsync()
    {
        _isBusy = true; OnPropertyChanged(nameof(CanStart)); StartCommand.RaiseCanExecuteChanged();
        try
        {
            if (!BarcodeScanning.IsSupported) { Status = "No supported camera is available on this device."; return; }
            var permission = await Permissions.CheckStatusAsync<Permissions.Camera>();
            if (permission != PermissionStatus.Granted) permission = await Permissions.RequestAsync<Permissions.Camera>();
            if (!_isActive) return;
            if (permission != PermissionStatus.Granted)
            {
                ShowSettings = true;
                Status = "Camera access is needed to scan. Enable it in app settings, then try again.";
                return;
            }
            ShowSettings = false; HasResult = false; _actionUri = null; OnPropertyChanged(nameof(HasAction));
            Status = "Hold the QR code inside the camera view.";
            IsScanning = true;
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); Status = "Unable to start the camera. Please try again."; }
        finally { _isBusy = false; OnPropertyChanged(nameof(CanStart)); StartCommand.RaiseCanExecuteChanged(); }
    }

    public void AcceptResult(string value)
    {
        if (!IsScanning || string.IsNullOrWhiteSpace(value)) return;
        IsScanning = false; StartCommand.RaiseCanExecuteChanged();
        Result = value;
        var text = value.Trim();
        _actionUri = null;
        if (Uri.TryCreate(text, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps) && !string.IsNullOrWhiteSpace(uri.Host))
        { ResultType = "Website"; ActionText = "Open website"; _actionUri = uri; }
        else if (Uri.TryCreate(text, UriKind.Absolute, out uri) && uri.Scheme is "mailto" or "tel" or "sms" && !string.IsNullOrWhiteSpace(uri.OriginalString[(uri.Scheme.Length + 1)..]))
        {
            ResultType = uri.Scheme switch { "mailto" => "Email", "tel" => "Phone number", _ => "Text message" };
            ActionText = uri.Scheme switch { "mailto" => "Open email app", "tel" => "Open dialer", _ => "Open messages" };
            _actionUri = uri;
        }
        else { ResultType = text.StartsWith("WIFI:", StringComparison.OrdinalIgnoreCase) ? "Wi-Fi details" : "Text"; ActionText = string.Empty; }
        OnPropertyChanged(nameof(HasAction)); HasResult = true; Status = "Scan complete. Review the content before opening it.";
    }

    public void Activate() => _isActive = true;
    public void Stop() { _isActive = false; IsScanning = false; StartCommand.RaiseCanExecuteChanged(); }
    private async Task CopyAsync()
    {
        try { await Clipboard.Default.SetTextAsync(Result); Status = "Copied to clipboard."; }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); Status = "Unable to copy. Please try again."; }
    }
    private async Task OpenAsync()
    {
        if (_actionUri is null) return;
        try
        {
            var opened = _actionUri.Scheme is "http" or "https"
                ? await Browser.Default.OpenAsync(_actionUri, BrowserLaunchMode.SystemPreferred)
                : await Launcher.Default.OpenAsync(_actionUri);
            if (!opened) Status = "No app could open this content.";
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); Status = "Unable to open this content on this device."; }
    }
}
