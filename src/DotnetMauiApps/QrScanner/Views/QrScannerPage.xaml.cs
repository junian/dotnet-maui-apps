using JunianDev.DotnetMauiApps.QrScanner.ViewModels;
using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;
using System.ComponentModel;

namespace JunianDev.DotnetMauiApps.QrScanner.Views;

public partial class QrScannerPage : ContentPage
{
    private readonly QrScannerViewModel _viewModel;
    private CameraBarcodeReaderView? _scanner;
    public QrScannerPage(QrScannerViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }
    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(QrScannerViewModel.IsScanning)) return;
        if (_viewModel.IsScanning)
        {
            _scanner = new CameraBarcodeReaderView { Options = new BarcodeReaderOptions { Formats = BarcodeFormat.QrCode, AutoRotate = true, Multiple = false }, IsDetecting = true };
            _scanner.BarcodesDetected += OnBarcodesDetected;
            CameraHost.Content = _scanner;
        }
        else if (_scanner is not null)
        {
            _scanner.IsDetecting = false;
            _scanner.BarcodesDetected -= OnBarcodesDetected;
            CameraHost.Content = null;
            _scanner.Handler?.DisconnectHandler();
            _scanner = null;
        }
    }
    private void OnBarcodesDetected(object? sender, BarcodeDetectionEventArgs e)
    {
        var value = e.Results.FirstOrDefault()?.Value;
        if (value is not null) MainThread.BeginInvokeOnMainThread(() => _viewModel.AcceptResult(value));
    }
    protected override void OnAppearing() { base.OnAppearing(); _viewModel.Activate(); }
    protected override void OnDisappearing() { _viewModel.Stop(); base.OnDisappearing(); }
}
