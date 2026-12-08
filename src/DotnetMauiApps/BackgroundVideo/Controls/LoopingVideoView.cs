namespace JunianDev.DotnetMauiApps.BackgroundVideo.Controls;

public sealed class LoopingVideoView : View
{
    public static readonly BindableProperty SourceProperty = BindableProperty.Create(nameof(Source), typeof(string), typeof(LoopingVideoView), "Orchestra.mp4");
    public string Source { get => (string)GetValue(SourceProperty); set => SetValue(SourceProperty, value); }
}
