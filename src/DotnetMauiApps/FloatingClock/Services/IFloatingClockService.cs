namespace JunianDev.DotnetMauiApps.FloatingClock.Services;

public interface IFloatingClockService
{
    bool IsSupported { get; }
    void AttachPreview(View preview);
    void DetachPreview();
    Task ShowFloatingClockAsync();
}
