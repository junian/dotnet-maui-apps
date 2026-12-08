using System.Collections.ObjectModel;
using JunianDev.DotnetMauiApps.Todo.Models;
using JunianDev.DotnetMauiApps.Todo.Services;
using JunianDev.DotnetMauiApps.ViewModels;

namespace JunianDev.DotnetMauiApps.Todo.ViewModels;

public sealed class TaskListViewModel : ObservableObject
{
    private readonly ITaskRepository _repository;
    private string _searchText = string.Empty;
    private bool _isRefreshing;
    public ObservableCollection<TaskItem> Tasks { get; } = [];
    public AsyncCommand LoadCommand { get; }
    public AsyncCommand AddCommand { get; }
    public AsyncCommand<TaskItem> OpenCommand { get; }
    public AsyncCommand<TaskItem> ToggleCompleteCommand { get; }
    public string SearchText { get => _searchText; set { if (SetProperty(ref _searchText, value)) _ = LoadAsync(); } }
    public bool IsRefreshing { get => _isRefreshing; set => SetProperty(ref _isRefreshing, value); }
    public TaskListViewModel(ITaskRepository repository)
    {
        _repository = repository;
        LoadCommand = new AsyncCommand(LoadAsync);
        AddCommand = new AsyncCommand(() => Shell.Current.GoToAsync(nameof(Views.TaskEditorPage)));
        OpenCommand = new AsyncCommand<TaskItem>(item => item is null ? Task.CompletedTask : Shell.Current.GoToAsync($"{nameof(Views.TaskEditorPage)}?id={item.Id}"));
        ToggleCompleteCommand = new AsyncCommand<TaskItem>(async item => { if (item is not null) await _repository.SaveAsync(item); });
    }
    public async Task LoadAsync()
    {
        IsRefreshing = true;
        try
        {
            var items = await _repository.GetAllAsync();
            var search = SearchText.Trim();
            var filtered = string.IsNullOrEmpty(search) ? items : items.Where(t => t.Title.Contains(search, StringComparison.OrdinalIgnoreCase) || t.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
            Tasks.Clear(); foreach (var item in filtered) Tasks.Add(item);
        }
        finally { IsRefreshing = false; }
    }
}
