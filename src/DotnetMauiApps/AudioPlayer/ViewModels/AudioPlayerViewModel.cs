using JunianDev.DotnetMauiApps.AudioPlayer.Services;
using JunianDev.DotnetMauiApps.ViewModels;

namespace JunianDev.DotnetMauiApps.AudioPlayer.ViewModels;

public sealed class AudioPlayerViewModel : ObservableObject
{
    private readonly IAudioPlayerService _player;
    private bool _isPlaying;
    public string CommandText => _isPlaying ? "Pause" : "Play";
    public AsyncCommand PlayPauseCommand { get; }
    public AudioPlayerViewModel(IAudioPlayerService player)
    {
        _player = player; _player.PlaybackCompleted += (_, _) => { _isPlaying = false; OnPropertyChanged(nameof(CommandText)); };
        PlayPauseCommand = new AsyncCommand(ToggleAsync);
    }
    private async Task ToggleAsync() { if (_isPlaying) _player.Pause(); else await _player.PlayAsync(); _isPlaying = !_isPlaying; OnPropertyChanged(nameof(CommandText)); }
}
