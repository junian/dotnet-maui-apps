namespace JunianDev.DotnetMauiApps.Controls;

public sealed class SoundWaveView : ContentView
{
    public static readonly BindableProperty IsPlayingProperty = BindableProperty.Create(
        nameof(IsPlaying), typeof(bool), typeof(SoundWaveView), false,
        propertyChanged: (bindable, _, _) => ((SoundWaveView)bindable).UpdateAnimation());

    private readonly BoxView[] _bars;
    public bool IsPlaying { get => (bool)GetValue(IsPlayingProperty); set => SetValue(IsPlayingProperty, value); }

    public SoundWaveView()
    {
        var layout = new HorizontalStackLayout { Spacing = 3, VerticalOptions = LayoutOptions.Center };
        _bars = [CreateBar(9), CreateBar(17), CreateBar(12), CreateBar(20), CreateBar(10)];
        foreach (var bar in _bars) layout.Children.Add(bar);
        Content = layout;
        HeightRequest = 24;
        SemanticProperties.SetDescription(this, "Audio playing");
        HandlerChanged += (_, _) => UpdateAnimation();
    }

    private static BoxView CreateBar(double height) => new()
    {
        Color = Color.FromArgb("#4165E8"), WidthRequest = 3, HeightRequest = height,
        CornerRadius = 1.5, VerticalOptions = LayoutOptions.Center
    };

    private void UpdateAnimation()
    {
        this.AbortAnimation("SoundWave");
        IsVisible = IsPlaying;
        foreach (var bar in _bars) bar.ScaleY = 1;
        if (!IsPlaying || Handler is null) return;
        var animation = new Animation();
        for (var i = 0; i < _bars.Length; i++)
        {
            var bar = _bars[i];
            var start = i % 2 == 0 ? 0.35 : 1.0;
            var end = i % 2 == 0 ? 1.0 : 0.35;
            animation.Add(0, 0.5, new Animation(value => bar.ScaleY = value, start, end, Easing.SinInOut));
            animation.Add(0.5, 1, new Animation(value => bar.ScaleY = value, end, start, Easing.SinInOut));
        }
        animation.Commit(this, "SoundWave", 16, 850, repeat: () => IsPlaying && Handler is not null);
    }
}
