using JunianDev.DotnetMauiApps.ViewModels;

namespace JunianDev.DotnetMauiApps.Controls;

public partial class BottomNavigation : ContentView
{
    public static readonly BindableProperty IsSettingsProperty = BindableProperty.Create(
        nameof(IsSettings), typeof(bool), typeof(BottomNavigation), false,
        propertyChanged: (view, _, _) => ((BottomNavigation)view).OnPropertyChanged(nameof(IsHome)));

    public bool IsSettings { get => (bool)GetValue(IsSettingsProperty); set => SetValue(IsSettingsProperty, value); }
    public bool IsHome => !IsSettings;
    public AsyncCommand HomeCommand { get; }
    public AsyncCommand SettingsCommand { get; }
    public AsyncCommand RandomCommand { get; }
    private bool _isNavigating;

    public BottomNavigation()
    {
        HomeCommand = new AsyncCommand(() => IsSettings ? Shell.Current.GoToAsync("..") : Task.CompletedTask);
        SettingsCommand = new AsyncCommand(() => IsSettings ? Task.CompletedTask : Shell.Current.GoToAsync(nameof(Settings.Views.SettingsPage)));
        RandomCommand = new AsyncCommand(OpenRandomAsync, () => !_isNavigating);
        InitializeComponent();
    }

    private async Task OpenRandomAsync()
    {
        _isNavigating = true;
        RandomCommand.RaiseCanExecuteChanged();
        try
        {
            var demos = HomeViewModel.DemoCatalog;
            var route = demos[Random.Shared.Next(demos.Count)].Route;
            if (IsSettings) await Shell.Current.GoToAsync("..");
            await Shell.Current.GoToAsync(route);
        }
        finally { _isNavigating = false; RandomCommand.RaiseCanExecuteChanged(); }
    }
}
