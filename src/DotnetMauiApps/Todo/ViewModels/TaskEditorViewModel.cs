using JunianDev.DotnetMauiApps.Todo.Models;
using JunianDev.DotnetMauiApps.Todo.Services;
using JunianDev.DotnetMauiApps.ViewModels;

namespace JunianDev.DotnetMauiApps.Todo.ViewModels;

public sealed class TaskEditorViewModel : ObservableObject, IQueryAttributable
{
    private readonly ITaskRepository _repository;
    private string _id = string.Empty, _title = string.Empty, _description = string.Empty;
    private DateTime _dueDate = DateTime.Today;
    private bool _isCompleted, _isEditMode;
    public string PageTitle => IsEditMode ? "Edit Task" : "New Task";
    public string Title { get => _title; set { if (SetProperty(ref _title, value)) SaveCommand.RaiseCanExecuteChanged(); } }
    public string Description { get => _description; set => SetProperty(ref _description, value); }
    public DateTime DueDate { get => _dueDate; set => SetProperty(ref _dueDate, value); }
    public bool IsCompleted { get => _isCompleted; set => SetProperty(ref _isCompleted, value); }
    public bool IsEditMode { get => _isEditMode; private set { if (SetProperty(ref _isEditMode, value)) OnPropertyChanged(nameof(PageTitle)); } }
    public AsyncCommand SaveCommand { get; }
    public AsyncCommand CancelCommand { get; }
    public AsyncCommand DeleteCommand { get; }
    public TaskEditorViewModel(ITaskRepository repository)
    {
        _repository = repository;
        SaveCommand = new AsyncCommand(SaveAsync, () => !string.IsNullOrWhiteSpace(Title));
        CancelCommand = new AsyncCommand(() => Shell.Current.GoToAsync(".."));
        DeleteCommand = new AsyncCommand(DeleteAsync);
    }
    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("id", out var value) || value is not string id) return;
        var item = await _repository.GetAsync(Uri.UnescapeDataString(id));
        if (item is null) return;
        _id = item.Id; Title = item.Title; Description = item.Description; DueDate = item.DueDate; IsCompleted = item.IsCompleted; IsEditMode = true;
    }
    private async Task SaveAsync() { await _repository.SaveAsync(new TaskItem { Id = _id, Title = Title.Trim(), Description = Description.Trim(), DueDate = DueDate, IsCompleted = IsCompleted }); await Shell.Current.GoToAsync(".."); }
    private async Task DeleteAsync()
    {
        if (!IsEditMode || !await Shell.Current.DisplayAlertAsync("Delete task", "Delete this task permanently?", "Delete", "Cancel")) return;
        await _repository.DeleteAsync(_id); await Shell.Current.GoToAsync("..");
    }
}
