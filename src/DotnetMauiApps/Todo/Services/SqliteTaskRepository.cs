using JunianDev.DotnetMauiApps.Todo.Models;
using SQLite;

namespace JunianDev.DotnetMauiApps.Todo.Services;

public sealed class SqliteTaskRepository : ITaskRepository
{
    private readonly SQLiteAsyncConnection _database;
    public SqliteTaskRepository()
    {
        var path = Path.Combine(FileSystem.AppDataDirectory, "todo.db3");
        _database = new SQLiteAsyncConnection(path);
        _database.CreateTableAsync<TaskItem>().GetAwaiter().GetResult();
    }
    public async Task<IReadOnlyList<TaskItem>> GetAllAsync() => await _database.Table<TaskItem>().OrderBy(t => t.DueDate).ToListAsync();
    public async Task<TaskItem?> GetAsync(string id) => await _database.Table<TaskItem>().FirstOrDefaultAsync(t => t.Id == id);
    public async Task SaveAsync(TaskItem item)
    {
        if (string.IsNullOrWhiteSpace(item.Id)) item.Id = Guid.NewGuid().ToString();
        if (await GetAsync(item.Id) is null) await _database.InsertAsync(item); else await _database.UpdateAsync(item);
    }
    public Task DeleteAsync(string id) => _database.DeleteAsync<TaskItem>(id);
}
