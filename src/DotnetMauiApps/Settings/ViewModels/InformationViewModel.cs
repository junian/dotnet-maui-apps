using JunianDev.DotnetMauiApps.ViewModels;

namespace JunianDev.DotnetMauiApps.Settings.ViewModels;

public sealed record InformationSection(string Heading, string Body);

public sealed class InformationViewModel : ObservableObject, IQueryAttributable
{
    private string _title = string.Empty;
    private string _subtitle = string.Empty;
    private IReadOnlyList<InformationSection> _sections = [];
    public string Title { get => _title; private set => SetProperty(ref _title, value); }
    public string Subtitle { get => _subtitle; private set => SetProperty(ref _subtitle, value); }
    public IReadOnlyList<InformationSection> Sections { get => _sections; private set => SetProperty(ref _sections, value); }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var section = query.TryGetValue("section", out var value) ? value?.ToString() : null;
        switch (section)
        {
            case "privacy":
                Title = "Privacy policy";
                Subtitle = "Your information stays on your device.";
                Sections =
                [
                    new("Information we collect", "JunianDev does not collect personal data, use analytics, or require an account in this app. The demos work offline; an internet connection is needed only when you choose to open an external link."),
                    new("Information stored on your device", "Todo tasks and your appearance preference are stored locally. Audio and video assets are bundled with the app and may be copied to the device cache for playback. Your device or its backup service may include app data in backups, depending on your settings."),
                    new("Camera and QR codes", "The QR Scanner asks for camera permission when you start scanning. It processes the camera image on your device to read QR codes. The app does not upload camera images or scanned content. You may choose to copy a result to the system clipboard or open it in another app."),
                    new("External links", "If you open a website, GitHub, an email address, a phone number, or another external action, your device opens another app. That app or service has its own privacy practices and may use an internet connection."),
                    new("Managing your data", "You can delete individual Todo tasks and revoke camera access in your device settings. Removing the app normally removes its local app data; device backups may be managed separately in your device or backup settings."),
                    new("Contact", "Questions about privacy? Visit juniandev.com or the project's GitHub repository, linked from Settings.")
                ];
                break;
            case "terms":
                Title = "Terms of service";
                Subtitle = "A few things to know before using the demos.";
                Sections =
                [
                    new("Using the app", "This app is a portfolio showcase provided by JunianDev. Its mini-apps are demonstrations and may change as the project develops. The background-video sign-in screen is a visual demonstration and does not create an account."),
                    new("Your content and choices", "You are responsible for the tasks you enter and the QR codes or links you choose to open. Review scanned content before opening it, and keep copies of anything important; local data can be lost if the app or device data is removed."),
                    new("External content", "Links and QR actions can open third-party websites or apps. Their content and services are outside this app, and their own terms and privacy policies apply."),
                    new("Availability and limitations", "The app is provided as a demonstration without a guarantee that it will be uninterrupted, error-free, or suitable for a particular purpose. Use it at your own discretion."),
                    new("Code and third-party assets", "The project source is available from the GitHub link in Settings under the license in the repository. Music, fonts, and other third-party assets may have their own license terms and attribution requirements."),
                    new("Questions", "Visit juniandev.com or the project's GitHub repository, linked from Settings.")
                ];
                break;
            default:
                Title = "About";
                Subtitle = "Small ideas, brought together in one app.";
                Sections =
                [
                    new(".NET MAUI Apps", "A collection of interactive mini-apps by JunianDev, built to showcase .NET MAUI and modern app development."),
                    new("Explore the demos", "Keep a clock in a floating window, manage local tasks, play an audio track, try a video background, explore custom fonts, or scan a QR code. Tap the dice on the home screen to discover a random mini-app."),
                    new("Built for Android", $"Version {AppInfo.Current.VersionString} ({AppInfo.Current.BuildString}). This release is designed for Android, with other platforms planned for the future."),
                    new("Credits", "Galway is by Kevin MacLeod (incompetech.com), licensed under Creative Commons Attribution 3.0. Fonts and other third-party components retain their respective licenses."),
                    new("Source code", "Explore the project on GitHub using the link in Settings, or visit juniandev.com for more projects and articles.")
                ];
                break;
        }
    }
}
