using Android.Media;

namespace JunianDev.DotnetMauiApps.AudioPlayer.Services;

public sealed class AndroidAudioPlayerService : IAudioPlayerService
{
    private MediaPlayer? _player;
    public event EventHandler? PlaybackCompleted;
    public async Task PlayAsync()
    {
        if (_player is null)
        {
            var destination = Path.Combine(FileSystem.CacheDirectory, "Galway.mp3");
            if (!File.Exists(destination))
                await using (var source = await FileSystem.OpenAppPackageFileAsync("Galway.mp3"))
                await using (var destinationStream = File.Create(destination)) await source.CopyToAsync(destinationStream);
            _player = new MediaPlayer();
            _player.SetDataSource(destination);
            _player.Prepared += (_, _) => _player.Start();
            _player.Completion += (_, _) => PlaybackCompleted?.Invoke(this, EventArgs.Empty);
            _player.PrepareAsync();
            return;
        }
        _player.Start();
    }
    public void Pause() => _player?.Pause();
    public void Dispose() { _player?.Release(); _player?.Dispose(); }
}
