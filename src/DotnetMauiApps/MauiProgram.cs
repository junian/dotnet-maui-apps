using Microsoft.Extensions.Logging;
using JunianDev.DotnetMauiApps.AudioPlayer.Services;
using JunianDev.DotnetMauiApps.AudioPlayer.ViewModels;
using JunianDev.DotnetMauiApps.Todo.Services;
using JunianDev.DotnetMauiApps.Todo.ViewModels;
using JunianDev.DotnetMauiApps.ViewModels;
using ZXing.Net.Maui.Controls;

namespace JunianDev.DotnetMauiApps;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseBarcodeReader()
			.AddPlatformImplementations()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
				fonts.AddFont("Pangolin-Regular.ttf", "Pangolin");
				fonts.AddFont("Oswald-Regular.ttf", "Oswald");
				fonts.AddFont("PlusJakartaSans-Regular.ttf", "Jakarta");
				fonts.AddFont("PlusJakartaSans-SemiBold.ttf", "JakartaSemiBold");
				fonts.AddFont("PlusJakartaSans-Bold.ttf", "JakartaBold");
			});

		builder.Services.AddSingleton<HomeViewModel>();
		builder.Services.AddSingleton<RandomDemoViewModel>();
		builder.Services.AddTransient<Settings.ViewModels.SettingsViewModel>();
		builder.Services.AddTransient<Settings.Views.SettingsPage>();
		builder.Services.AddSingleton<AppShell>();
		builder.Services.AddSingleton<MainPage>();
		builder.Services.AddTransient<Todo.Views.TaskListPage>();
		builder.Services.AddTransient<Todo.Views.TaskEditorPage>();
		builder.Services.AddTransient<AudioPlayer.Views.AudioPlayerPage>();
		builder.Services.AddTransient<BackgroundVideo.Views.BackgroundVideoPage>();
		builder.Services.AddTransient<CustomFont.Views.CustomFontPage>();
		builder.Services.AddTransient<QrScanner.Views.QrScannerPage>();
		builder.Services.AddTransient<QrScanner.ViewModels.QrScannerViewModel>();
		builder.Services.AddTransient<FloatingClock.Views.FloatingClockPage>();
		builder.Services.AddTransient<FloatingClock.ViewModels.FloatingClockViewModel>();
		builder.Services.AddSingleton<ITaskRepository, SqliteTaskRepository>();
		builder.Services.AddTransient<TaskListViewModel>();
		builder.Services.AddTransient<TaskEditorViewModel>();
		builder.Services.AddSingleton<AudioPlayerViewModel>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
