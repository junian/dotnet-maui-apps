using JunianDev.DotnetMauiApps.ViewModels;

namespace JunianDev.DotnetMauiApps.CustomFont.ViewModels;

public sealed class CustomFontViewModel
{
    public AsyncCommand OpenArticleCommand { get; } = new(() => Browser.Default.OpenAsync("https://www.junian.dev/blog/xamarin-forms-android-custom-font/", BrowserLaunchMode.SystemPreferred));
}
