namespace JunianDev.DotnetMauiApps.Settings.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage() { InitializeComponent(); BindingContext = new ViewModels.SettingsViewModel(); }
}
