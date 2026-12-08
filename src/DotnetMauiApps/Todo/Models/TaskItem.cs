using SQLite;

namespace JunianDev.DotnetMauiApps.Todo.Models;

public sealed class TaskItem
{
    [PrimaryKey] public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DueDate { get; set; } = DateTime.Today;
    public bool IsCompleted { get; set; }
}
