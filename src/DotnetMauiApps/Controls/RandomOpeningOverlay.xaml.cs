using JunianDev.DotnetMauiApps.ViewModels;

namespace JunianDev.DotnetMauiApps.Controls;

public partial class RandomOpeningOverlay : ContentView
{
    public RandomOpeningOverlay()
    {
        InitializeComponent();
        PropertyChanged += async (_, e) =>
        {
            if (e.PropertyName != nameof(IsVisible) || !IsVisible) return;
            PopupCard.Scale = 0.88;
            PopupCard.Opacity = 0;
            RollingDice.Rotation = 0;
            await Task.WhenAll(PopupCard.ScaleToAsync(1, 220, Easing.CubicOut), PopupCard.FadeToAsync(1, 180), RollingDice.RotateToAsync(360, RandomDemoViewModel.RollDurationMs - 50, Easing.CubicInOut));
            RollingDice.Rotation = 0;
        };
    }
}
