namespace JunianDev.DotnetMauiApps.ViewModels;

public sealed class RandomDemoViewModel : ObservableObject
{
    public const uint RollDurationMs = 1200;
    private const int FaceIntervalMs = 100;
    private bool _isRolling, _isOpening;
    private string _message = string.Empty, _diceFaceSource = "dice.png";
    public bool IsRolling { get => _isRolling; private set { if (SetProperty(ref _isRolling, value)) OnPropertyChanged(nameof(IsRevealing)); } }
    public bool IsOpening { get => _isOpening; private set { if (SetProperty(ref _isOpening, value)) OnPropertyChanged(nameof(IsRevealing)); } }
    public bool IsRevealing => IsOpening && !IsRolling;
    public string Message { get => _message; private set => SetProperty(ref _message, value); }
    public string DiceFaceSource { get => _diceFaceSource; private set => SetProperty(ref _diceFaceSource, value); }
    public AsyncCommand<bool> OpenRandomCommand { get; }

    public RandomDemoViewModel() => OpenRandomCommand = new AsyncCommand<bool>(OpenRandomAsync);

    private async Task OpenRandomAsync(bool fromSettings)
    {
        if (IsRolling || IsOpening) return;
        var origin = Shell.Current.CurrentPage;
        var demo = HomeViewModel.DemoCatalog[Random.Shared.Next(HomeViewModel.DemoCatalog.Count)];
        try
        {
            Message = "Choosing a mini app for you...";
            IsRolling = true;
            IsOpening = true;
            var previousFace = 0;
            for (var i = 0; i < RollDurationMs / FaceIntervalMs; i++)
            {
                var face = Random.Shared.Next(1, 7);
                if (face == previousFace) face = face % 6 + 1;
                DiceFaceSource = $"dice_face_{face}.png";
                previousFace = face;
                await Task.Delay(FaceIntervalMs);
                if (Shell.Current.CurrentPage != origin) return;
            }
            Message = $"Opening {demo.Name} ...";
            IsRolling = false;
            await Task.Delay(1200);
            if (Shell.Current.CurrentPage != origin) return;
            if (fromSettings) await Shell.Current.GoToAsync("..");
            await Shell.Current.GoToAsync(demo.Route);
        }
        finally { IsRolling = false; IsOpening = false; }
    }
}
