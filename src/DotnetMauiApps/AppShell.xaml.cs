namespace JunianDev.DotnetMauiApps;

public partial class AppShell : Shell
{
	public AppShell(MainPage mainPage)
	{
		InitializeComponent();
		HomeContent.Content = mainPage;
		Routing.RegisterRoute(nameof(Todo.Views.TaskListPage), typeof(Todo.Views.TaskListPage));
		Routing.RegisterRoute(nameof(Todo.Views.TaskEditorPage), typeof(Todo.Views.TaskEditorPage));
		Routing.RegisterRoute(nameof(AudioPlayer.Views.AudioPlayerPage), typeof(AudioPlayer.Views.AudioPlayerPage));
		Routing.RegisterRoute(nameof(BackgroundVideo.Views.BackgroundVideoPage), typeof(BackgroundVideo.Views.BackgroundVideoPage));
		Routing.RegisterRoute(nameof(CustomFont.Views.CustomFontPage), typeof(CustomFont.Views.CustomFontPage));
		Routing.RegisterRoute(nameof(Settings.Views.SettingsPage), typeof(Settings.Views.SettingsPage));
		Routing.RegisterRoute(nameof(QrScanner.Views.QrScannerPage), typeof(QrScanner.Views.QrScannerPage));
		Routing.RegisterRoute(nameof(Settings.Views.InformationPage), typeof(Settings.Views.InformationPage));
		Routing.RegisterRoute(nameof(FloatingClock.Views.FloatingClockPage), typeof(FloatingClock.Views.FloatingClockPage));
	}
}
