using JunianDev.DotnetMauiApps.Todo.Models;

namespace JunianDev.DotnetMauiApps.Todo.Services;

public interface ITaskRepository
{
    Task<IReadOnlyList<TaskItem>> GetAllAsync();
    Task<TaskItem?> GetAsync(string id);
    Task SaveAsync(TaskItem item);
    Task DeleteAsync(string id);
}
