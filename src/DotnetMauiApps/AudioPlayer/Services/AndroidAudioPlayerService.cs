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
            var player = new MediaPlayer();
            try
            {
                player.SetAudioAttributes(new AudioAttributes.Builder()!
                    .SetUsage(AudioUsageKind.Media)!
                    .SetContentType(AudioContentType.Music)!
                    .Build()!);
                player.SetDataSource(destination);
                player.Completion += (_, _) => PlaybackCompleted?.Invoke(this, EventArgs.Empty);
                player.Prepare();
                _player = player;
            }
            catch
            {
                player.Release();
                player.Dispose();
                throw;
            }
        }
        _player.Start();
    }
    public void Pause() => _player?.Pause();
    public void Dispose() { _player?.Release(); _player?.Dispose(); }
}
