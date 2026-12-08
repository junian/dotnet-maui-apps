namespace DotnetMauiApps.AudioPlayer.Services;
public interface IAudioPlayerService : IDisposable
{
    event EventHandler? PlaybackCompleted;
    Task PlayAsync();
    void Pause();
}
