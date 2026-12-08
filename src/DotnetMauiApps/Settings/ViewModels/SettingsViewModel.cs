using JunianDev.DotnetMauiApps.ViewModels;

namespace JunianDev.DotnetMauiApps.Settings.ViewModels;

public sealed class SettingsViewModel : ObservableObject
{
    private const string ThemeKey = "appearance.theme";
    private string _selectedTheme = Preferences.Default.Get(ThemeKey, "System");
    public IReadOnlyList<string> Themes { get; } = ["System", "Light", "Dark"];
    public Command<string> SelectThemeCommand { get; }
    public AsyncCommand OpenGitHubCommand { get; } = new(() => Browser.Default.OpenAsync("https://github.com/junian/dotnet-maui-apps", BrowserLaunchMode.SystemPreferred));
    public AsyncCommand OpenAboutCommand { get; } = new(() => Shell.Current.GoToAsync($"{nameof(Views.InformationPage)}?section=about"));
    public AsyncCommand OpenPrivacyCommand { get; } = new(() => Shell.Current.GoToAsync($"{nameof(Views.InformationPage)}?section=privacy"));
    public AsyncCommand OpenTermsCommand { get; } = new(() => Shell.Current.GoToAsync($"{nameof(Views.InformationPage)}?section=terms"));
    public RandomDemoViewModel RandomDemo { get; }
    public SettingsViewModel(RandomDemoViewModel randomDemo)
    {
        RandomDemo = randomDemo;
        SelectThemeCommand = new Command<string>(theme => SelectedTheme = theme);
    }
    public string SelectedTheme
    {
        get => _selectedTheme;
        set
        {
            if (!Themes.Contains(value) || !SetProperty(ref _selectedTheme, value)) return;
            Preferences.Default.Set(ThemeKey, value);
            if (Application.Current is { } app) app.UserAppTheme = ParseTheme(value);
        }
    }
    public static AppTheme ReadTheme() => ParseTheme(Preferences.Default.Get(ThemeKey, "System"));
    private static AppTheme ParseTheme(string value) => value switch { "Light" => AppTheme.Light, "Dark" => AppTheme.Dark, _ => AppTheme.Unspecified };
}
