using System.Collections.ObjectModel;
using System.Windows.Input;
using JunianDev.DotnetMauiApps.AudioPlayer.ViewModels;

namespace JunianDev.DotnetMauiApps.ViewModels;

public sealed class HomeViewModel
{
    public static IReadOnlyList<(string Icon, string Name, string Description, string Route)> DemoCatalog { get; } =
    [
        ("demo_clock.png", "Floating Clock", "Keep the date and time in a picture-in-picture window.", nameof(FloatingClock.Views.FloatingClockPage)),
        ("demo_todo.png", "Todo", "SQLite task manager with search, editing, and completion.", nameof(Todo.Views.TaskListPage)),
        ("demo_audio.png", "Audio Player", "Play and pause the original Galway audio asset.", nameof(AudioPlayer.Views.AudioPlayerPage)),
        ("demo_video.png", "Background Video", "Android native looping video behind a sign-in UI.", nameof(BackgroundVideo.Views.BackgroundVideoPage)),
        ("demo_font.png", "Custom Font", "Bundled Pangolin and Oswald font showcase.", nameof(CustomFont.Views.CustomFontPage)),
        ("demo_qr.png", "QR Scanner", "Scan QR codes, explore their contents, and copy or open them.", nameof(QrScanner.Views.QrScannerPage))
    ];
    public ObservableCollection<DemoItem> Demos { get; }
    public RandomDemoViewModel RandomDemo { get; }
    public HomeViewModel(AudioPlayerViewModel audioPlayer, RandomDemoViewModel randomDemo)
    {
        RandomDemo = randomDemo;
        Demos = new ObservableCollection<DemoItem>(DemoCatalog.Select(demo => new DemoItem(demo.Icon, demo.Name, demo.Description, demo.Route,
            demo.Route == nameof(AudioPlayer.Views.AudioPlayerPage) ? audioPlayer : null)));
    }
}

public sealed class DemoItem : ObservableObject
{
    private readonly AudioPlayerViewModel? _audioPlayer;
    public string Icon { get; }
    public string Name { get; }
    public string Description { get; }
    public ICommand OpenCommand { get; }
    public bool IsPlaying => _audioPlayer?.IsPlaying == true;
    public DemoItem(string icon, string name, string description, string route, AudioPlayerViewModel? audioPlayer = null)
    {
        Icon = icon; Name = name; Description = description;
        _audioPlayer = audioPlayer;
        if (_audioPlayer is not null) _audioPlayer.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(AudioPlayerViewModel.IsPlaying)) OnPropertyChanged(nameof(IsPlaying)); };
        OpenCommand = new AsyncCommand(() => Shell.Current.GoToAsync(route));
    }
}
