using Android.Widget;
using Android.Views;
using JunianDev.DotnetMauiApps.BackgroundVideo.Controls;
using Microsoft.Maui.Handlers;

namespace JunianDev.DotnetMauiApps.BackgroundVideo.Platforms.Android;

public sealed class LoopingVideoViewHandler : ViewHandler<LoopingVideoView, FrameLayout>
{
    private VideoView? _videoView;
    private int _videoWidth;
    private int _videoHeight;
    public LoopingVideoViewHandler() : base(ViewMapper) { }
    protected override FrameLayout CreatePlatformView()
    {
        var container = new FrameLayout(Context) { KeepScreenOn = true };
        container.SetClipChildren(true);
        _videoView = new VideoView(Context);
        container.AddView(_videoView, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent, GravityFlags.Center));
        return container;
    }
    protected override void ConnectHandler(FrameLayout platformView)
    {
        base.ConnectHandler(platformView);
        platformView.LayoutChange += OnLayoutChanged;
        PrepareVideoAsync(_videoView!, VirtualView.Source);
    }
    protected override void DisconnectHandler(FrameLayout platformView)
    {
        platformView.LayoutChange -= OnLayoutChanged;
        _videoView?.StopPlayback();
        base.DisconnectHandler(platformView);
    }
    private async void PrepareVideoAsync(VideoView videoView, string sourceName)
    {
        try
        {
            var path = Path.Combine(FileSystem.CacheDirectory, sourceName);
            if (!File.Exists(path))
                await using (var source = await FileSystem.OpenAppPackageFileAsync(sourceName))
                await using (var target = File.Create(path)) await source.CopyToAsync(target);
            videoView.SetVideoPath(path);
            videoView.SetOnPreparedListener(new PreparedListener(this, videoView));
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Unable to load background video: {ex}"); }
    }
    private void OnLayoutChanged(object? sender, global::Android.Views.View.LayoutChangeEventArgs e) => UpdateVideoSize();

    private void UpdateVideoSize()
    {
        if (_videoView is null || PlatformView is null || _videoWidth <= 0 || _videoHeight <= 0 || PlatformView.Width <= 0 || PlatformView.Height <= 0) return;
        var scale = Math.Max((double)PlatformView.Width / _videoWidth, (double)PlatformView.Height / _videoHeight);
        var width = (int)Math.Ceiling(_videoWidth * scale);
        var height = (int)Math.Ceiling(_videoHeight * scale);
        if (_videoView.LayoutParameters is FrameLayout.LayoutParams current && current.Width == width && current.Height == height) return;
        _videoView.LayoutParameters = new FrameLayout.LayoutParams(width, height, GravityFlags.Center);
    }

    private sealed class PreparedListener(LoopingVideoViewHandler handler, VideoView videoView) : Java.Lang.Object, global::Android.Media.MediaPlayer.IOnPreparedListener
    {
        public void OnPrepared(global::Android.Media.MediaPlayer? mediaPlayer)
        {
            if (mediaPlayer is null) return;
            handler._videoWidth = mediaPlayer.VideoWidth;
            handler._videoHeight = mediaPlayer.VideoHeight;
            handler.UpdateVideoSize();
            mediaPlayer.Looping = true;
            videoView.Start();
        }
    }
}
