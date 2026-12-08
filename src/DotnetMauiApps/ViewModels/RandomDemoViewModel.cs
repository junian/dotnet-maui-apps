namespace JunianDev.DotnetMauiApps.ViewModels;

public sealed class RandomDemoViewModel : ObservableObject
{
    private bool _isRolling, _isOpening;
    private string _message = string.Empty;
    public bool IsRolling { get => _isRolling; private set => SetProperty(ref _isRolling, value); }
    public bool IsOpening { get => _isOpening; private set => SetProperty(ref _isOpening, value); }
    public string Message { get => _message; private set => SetProperty(ref _message, value); }
    public AsyncCommand<bool> OpenRandomCommand { get; }

    public RandomDemoViewModel() => OpenRandomCommand = new AsyncCommand<bool>(OpenRandomAsync);

    private async Task OpenRandomAsync(bool fromSettings)
    {
        if (IsRolling || IsOpening) return;
        var origin = Shell.Current.CurrentPage;
        var demo = HomeViewModel.DemoCatalog[Random.Shared.Next(HomeViewModel.DemoCatalog.Count)];
        try
        {
            IsRolling = true;
            await Task.Delay(700);
            if (Shell.Current.CurrentPage != origin) return;
            Message = $"Opening {demo.Name} ...";
            IsOpening = true;
            IsRolling = false;
            await Task.Delay(1200);
            if (Shell.Current.CurrentPage != origin) return;
            if (fromSettings) await Shell.Current.GoToAsync("..");
            await Shell.Current.GoToAsync(demo.Route);
        }
        finally { IsRolling = false; IsOpening = false; }
    }
}
