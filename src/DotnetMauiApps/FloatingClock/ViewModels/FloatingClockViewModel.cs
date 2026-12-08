using JunianDev.DotnetMauiApps.FloatingClock.Services;
using JunianDev.DotnetMauiApps.ViewModels;

namespace JunianDev.DotnetMauiApps.FloatingClock.ViewModels;

public sealed class FloatingClockViewModel : ObservableObject
{
    private readonly IFloatingClockService _service;
    private readonly IDispatcherTimer _timer;
    private string _time = string.Empty, _date = string.Empty, _status = string.Empty;
    public string Time { get => _time; private set => SetProperty(ref _time, value); }
    public string Date { get => _date; private set => SetProperty(ref _date, value); }
    public string Status { get => _status; private set => SetProperty(ref _status, value); }
    public AsyncCommand FloatCommand { get; }

    public FloatingClockViewModel(IFloatingClockService service)
    {
        _service = service;
        _timer = Application.Current!.Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += (_, _) => UpdateClock();
        FloatCommand = new AsyncCommand(ShowFloatingClockAsync);
        UpdateClock();
    }
    public void Start() { UpdateClock(); _timer.Start(); }
    public void Stop() { _timer.Stop(); _service.DetachPreview(); }
    public void AttachPreview(View preview) => _service.AttachPreview(preview);
    private void UpdateClock()
    {
        var now = DateTime.Now;
        Time = now.ToString("HH:mm:ss");
        Date = now.ToString("dddd, d MMMM yyyy");
    }
    private async Task ShowFloatingClockAsync()
    {
        if (!_service.IsSupported)
        {
            Status = "Picture-in-Picture is not available on this device.";
            return;
        }
        try { await _service.ShowFloatingClockAsync(); Status = string.Empty; }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); Status = "Could not open the floating clock. Check that Picture-in-Picture is allowed for this app."; }
    }
}
