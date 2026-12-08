namespace JunianDev.DotnetMauiApps.Todo.Views;
public partial class TaskListPage : ContentPage
{
    private readonly ViewModels.TaskListViewModel _viewModel;
    public TaskListPage(ViewModels.TaskListViewModel viewModel) { InitializeComponent(); BindingContext = _viewModel = viewModel; }
    protected override async void OnAppearing() { base.OnAppearing(); await _viewModel.LoadAsync(); }
}
