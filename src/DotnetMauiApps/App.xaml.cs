using Microsoft.Extensions.DependencyInjection;

namespace JunianDev.DotnetMauiApps;

public partial class App : Application
{
	private readonly IServiceProvider _services;
	public App(IServiceProvider services)
	{
		InitializeComponent();
		UserAppTheme = Settings.ViewModels.SettingsViewModel.ReadTheme();
		_services = services;
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(_services.GetRequiredService<AppShell>());
	}
}
