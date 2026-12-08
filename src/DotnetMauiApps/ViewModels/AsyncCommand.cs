using System.Windows.Input;

namespace JunianDev.DotnetMauiApps.ViewModels;

public sealed class AsyncCommand : ICommand
{
    private readonly Func<Task> _execute;
    private readonly Func<bool>? _canExecute;
    public event EventHandler? CanExecuteChanged;
    public AsyncCommand(Func<Task> execute, Func<bool>? canExecute = null) { _execute = execute; _canExecute = canExecute; }
    public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;
    public async void Execute(object? parameter) => await _execute();
    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}

public sealed class AsyncCommand<T> : ICommand
{
    private readonly Func<T?, Task> _execute;
    public event EventHandler? CanExecuteChanged { add { } remove { } }
    public AsyncCommand(Func<T?, Task> execute) => _execute = execute;
    public bool CanExecute(object? parameter) => true;
    public async void Execute(object? parameter) => await _execute((T?)parameter);
}
