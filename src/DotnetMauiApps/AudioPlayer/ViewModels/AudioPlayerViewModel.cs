using JunianDev.DotnetMauiApps.AudioPlayer.Services;
using JunianDev.DotnetMauiApps.ViewModels;

namespace JunianDev.DotnetMauiApps.AudioPlayer.ViewModels;

public sealed class AudioPlayerViewModel : ObservableObject
{
    private readonly IAudioPlayerService _player;
    private bool _isPlaying;
    private bool _isBusy;
    public bool IsPlaying { get => _isPlaying; private set { if (SetProperty(ref _isPlaying, value)) OnPropertyChanged(nameof(CommandText)); } }
    public string CommandText => _isPlaying ? "Pause" : "Play";
    public AsyncCommand PlayPauseCommand { get; }
    public AsyncCommand OpenArticleCommand { get; } = new(() => Browser.Default.OpenAsync("https://www.junian.dev/blog/xamarin-forms-play-audio/", BrowserLaunchMode.SystemPreferred));
    public AudioPlayerViewModel(IAudioPlayerService player)
    {
        _player = player; _player.PlaybackCompleted += (_, _) => MainThread.BeginInvokeOnMainThread(() => IsPlaying = false);
        PlayPauseCommand = new AsyncCommand(ToggleAsync, () => !_isBusy);
    }
    private async Task ToggleAsync()
    {
        _isBusy = true;
        PlayPauseCommand.RaiseCanExecuteChanged();
        try
        {
            if (_isPlaying) _player.Pause(); else await _player.PlayAsync();
            IsPlaying = !IsPlaying;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            await Shell.Current.DisplayAlertAsync("Audio unavailable", "The audio could not be played. Please try again.", "OK");
        }
        finally { _isBusy = false; PlayPauseCommand.RaiseCanExecuteChanged(); }
    }
}
