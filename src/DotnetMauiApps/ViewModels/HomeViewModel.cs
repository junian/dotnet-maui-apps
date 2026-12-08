using System.Collections.ObjectModel;
using System.Windows.Input;

namespace JunianDev.DotnetMauiApps.ViewModels;

public sealed class HomeViewModel
{
    public ObservableCollection<DemoItem> Demos { get; } =
    [
        new("✓", "Todo", "SQLite task manager with search, editing, and completion.", nameof(Todo.Views.TaskListPage)),
        new("♫", "Audio Player", "Play and pause the original Galway audio asset.", nameof(AudioPlayer.Views.AudioPlayerPage)),
        new("▶", "Background Video", "Android native looping video behind a sign-in UI.", nameof(BackgroundVideo.Views.BackgroundVideoPage)),
        new("Aa", "Custom Font", "Bundled Pangolin and Oswald font showcase.", nameof(CustomFont.Views.CustomFontPage))
    ];
}

public sealed class DemoItem
{
    public string Icon { get; }
    public string Name { get; }
    public string Description { get; }
    public ICommand OpenCommand { get; }
    public DemoItem(string icon, string name, string description, string route)
    {
        Icon = icon; Name = name; Description = description;
        OpenCommand = new AsyncCommand(() => Shell.Current.GoToAsync(route));
    }
}
