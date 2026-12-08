using Android.Widget;
using JunianDev.DotnetMauiApps.BackgroundVideo.Controls;
using Microsoft.Maui.Handlers;

namespace JunianDev.DotnetMauiApps.BackgroundVideo.Platforms.Android;

public sealed class LoopingVideoViewHandler : ViewHandler<LoopingVideoView, VideoView>
{
    public LoopingVideoViewHandler() : base(ViewMapper) { }
    protected override VideoView CreatePlatformView() => new(Context) { KeepScreenOn = true };
    protected override void ConnectHandler(VideoView platformView)
    {
        base.ConnectHandler(platformView);
        PrepareVideoAsync(platformView, VirtualView.Source);
    }
    protected override void DisconnectHandler(VideoView platformView)
    {
        platformView.StopPlayback();
        base.DisconnectHandler(platformView);
    }
    private static async void PrepareVideoAsync(VideoView videoView, string sourceName)
    {
        try
        {
            var path = Path.Combine(FileSystem.CacheDirectory, sourceName);
            if (!File.Exists(path))
                await using (var source = await FileSystem.OpenAppPackageFileAsync(sourceName))
                await using (var target = File.Create(path)) await source.CopyToAsync(target);
            videoView.SetVideoPath(path);
            videoView.SetOnPreparedListener(new PreparedListener(videoView));
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Unable to load background video: {ex}"); }
    }
    private sealed class PreparedListener(VideoView videoView) : Java.Lang.Object, global::Android.Media.MediaPlayer.IOnPreparedListener
    {
        public void OnPrepared(global::Android.Media.MediaPlayer? mediaPlayer) { if (mediaPlayer is not null) mediaPlayer.Looping = true; videoView.Start(); }
    }
}
