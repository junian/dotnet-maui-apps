using AVFoundation;
using Foundation;
using JunianDev.DotnetMauiApps.AudioPlayer.Services;

namespace JunianDev.DotnetMauiApps.Platforms.iOS.AudioPlayer;

public sealed class IosAudioPlayerService : IAudioPlayerService
{
    private AVAudioPlayer? _player;
    public event EventHandler? PlaybackCompleted;

    public async Task PlayAsync()
    {
        if (_player is null)
        {
            var path = Path.Combine(FileSystem.CacheDirectory, "Galway.mp3");
            if (!File.Exists(path))
            {
                await using var source = await FileSystem.OpenAppPackageFileAsync("Galway.mp3");
                await using var target = File.Create(path);
                await source.CopyToAsync(target);
            }
            var session = AVAudioSession.SharedInstance();
            if (!session.SetCategory(AVAudioSessionCategory.Playback, default, out var sessionError))
                throw new InvalidOperationException(sessionError?.LocalizedDescription ?? "Unable to configure audio playback.");
            if (!session.SetActive(true, out var activeError))
                throw new InvalidOperationException(activeError?.LocalizedDescription ?? "Unable to activate audio playback.");
            _player = AVAudioPlayer.FromUrl(NSUrl.FromFilename(path), out var error)
                ?? throw new InvalidOperationException(error?.LocalizedDescription ?? "Unable to load audio.");
            _player.FinishedPlaying += (_, _) => PlaybackCompleted?.Invoke(this, EventArgs.Empty);
            _player.PrepareToPlay();
        }
        if (!_player.Play()) throw new InvalidOperationException("Unable to start audio playback.");
    }
    public void Pause() => _player?.Pause();
    public void Dispose() { _player?.Stop(); _player?.Dispose(); _player = null; }
}
