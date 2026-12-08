namespace JunianDev.DotnetMauiApps;

public partial class MainPage : ContentPage
{
	public MainPage(ViewModels.HomeViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}
