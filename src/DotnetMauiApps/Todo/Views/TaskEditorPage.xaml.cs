namespace JunianDev.DotnetMauiApps.Todo.Views;
public partial class TaskEditorPage : ContentPage { public TaskEditorPage(ViewModels.TaskEditorViewModel viewModel) { InitializeComponent(); BindingContext = viewModel; } }
