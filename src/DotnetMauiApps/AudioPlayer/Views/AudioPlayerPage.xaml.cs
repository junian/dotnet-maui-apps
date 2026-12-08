namespace JunianDev.DotnetMauiApps.AudioPlayer.Views;
public partial class AudioPlayerPage : ContentPage { public AudioPlayerPage(ViewModels.AudioPlayerViewModel viewModel) { InitializeComponent(); BindingContext = viewModel; } }
