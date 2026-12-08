using JunianDev.DotnetMauiApps.FloatingClock.ViewModels;

namespace JunianDev.DotnetMauiApps.FloatingClock.Views;

public partial class FloatingClockPage : ContentPage
{
    private readonly FloatingClockViewModel _viewModel;
    public FloatingClockPage(FloatingClockViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        ClockPreview.SizeChanged += (_, _) => { if (ClockPreview.Width > 0) ClockPreview.HeightRequest = ClockPreview.Width * 9 / 16; };
        ClockPreview.Loaded += (_, _) => _viewModel.AttachPreview(ClockPreview);
    }
    protected override void OnAppearing() { base.OnAppearing(); _viewModel.Start(); if (ClockPreview.Handler is not null) _viewModel.AttachPreview(ClockPreview); }
    protected override void OnDisappearing() { _viewModel.Stop(); base.OnDisappearing(); }
}
