using JunianDev.DotnetMauiApps.ViewModels;

namespace JunianDev.DotnetMauiApps.BackgroundVideo.ViewModels;

public sealed class BackgroundVideoViewModel
{
    public AsyncCommand OpenArticleCommand { get; } = new(() => Browser.Default.OpenAsync("https://www.junian.dev/blog/xamarin-forms-video-background/", BrowserLaunchMode.SystemPreferred));
}
