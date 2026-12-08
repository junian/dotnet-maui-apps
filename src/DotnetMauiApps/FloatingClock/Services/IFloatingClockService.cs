namespace JunianDev.DotnetMauiApps.FloatingClock.Services;

public interface IFloatingClockService
{
    bool IsSupported { get; }
    void ShowFloatingClock();
}
