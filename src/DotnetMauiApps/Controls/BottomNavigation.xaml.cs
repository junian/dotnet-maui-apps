using JunianDev.DotnetMauiApps.ViewModels;
using System.ComponentModel;

namespace JunianDev.DotnetMauiApps.Controls;

public partial class BottomNavigation : ContentView
{
    public static readonly BindableProperty IsSettingsProperty = BindableProperty.Create(
        nameof(IsSettings), typeof(bool), typeof(BottomNavigation), false,
        propertyChanged: (view, _, _) => ((BottomNavigation)view).OnPropertyChanged(nameof(IsHome)));

    public bool IsSettings { get => (bool)GetValue(IsSettingsProperty); set => SetValue(IsSettingsProperty, value); }
    public bool IsHome => !IsSettings;
    public static readonly BindableProperty RandomStateProperty = BindableProperty.Create(nameof(RandomState), typeof(RandomDemoViewModel), typeof(BottomNavigation), propertyChanged: OnRandomStateChanged);
    public RandomDemoViewModel? RandomState { get => (RandomDemoViewModel?)GetValue(RandomStateProperty); set => SetValue(RandomStateProperty, value); }
    public AsyncCommand HomeCommand { get; }
    public AsyncCommand SettingsCommand { get; }

    public BottomNavigation()
    {
        HomeCommand = new AsyncCommand(() => IsSettings ? Shell.Current.GoToAsync("..") : Task.CompletedTask);
        SettingsCommand = new AsyncCommand(() => IsSettings ? Task.CompletedTask : Shell.Current.GoToAsync(nameof(Settings.Views.SettingsPage)));
        InitializeComponent();
        HandlerChanged += (_, _) => UpdateRandomSubscription();
    }
    private static void OnRandomStateChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var nav = (BottomNavigation)bindable;
        if (oldValue is RandomDemoViewModel oldState) oldState.PropertyChanged -= nav.OnRandomPropertyChanged;
        nav.UpdateRandomSubscription();
    }
    private void UpdateRandomSubscription()
    {
        if (RandomState is null) return;
        RandomState.PropertyChanged -= OnRandomPropertyChanged;
        if (Handler is not null) RandomState.PropertyChanged += OnRandomPropertyChanged;
    }
    private async void OnRandomPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(RandomDemoViewModel.IsRolling)) return;
        if (RandomState?.IsRolling == true && IsVisible && Handler is not null)
        {
            DiceButton.Rotation = 0;
            await DiceButton.RotateToAsync(360, RandomDemoViewModel.RollDurationMs - 50, Easing.CubicInOut);
            DiceButton.Rotation = 0;
        }
    }
}
