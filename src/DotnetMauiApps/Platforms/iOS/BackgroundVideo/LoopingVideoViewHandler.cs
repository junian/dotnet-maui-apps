using AVFoundation;
using Foundation;
using JunianDev.DotnetMauiApps.BackgroundVideo.Controls;
using Microsoft.Maui.Handlers;
using UIKit;

namespace JunianDev.DotnetMauiApps.Platforms.iOS.BackgroundVideo;

public sealed class LoopingVideoViewHandler : ViewHandler<LoopingVideoView, VideoContainer>
{
    private AVQueuePlayer? _player;
    private AVPlayerLooper? _looper;
    private CancellationTokenSource? _cancellation;
    public LoopingVideoViewHandler() : base(ViewMapper) { }
    protected override VideoContainer CreatePlatformView() => new();
    protected override void ConnectHandler(VideoContainer platformView)
    {
        base.ConnectHandler(platformView);
        _cancellation = new CancellationTokenSource();
        LoadAsync(platformView, VirtualView.Source, _cancellation.Token);
    }
    protected override void DisconnectHandler(VideoContainer platformView)
    {
        _cancellation?.Cancel(); _cancellation?.Dispose(); _cancellation = null;
        _player?.Pause(); platformView.PlayerLayer.Player = null;
        _looper?.Dispose(); _looper = null; _player?.Dispose(); _player = null;
        base.DisconnectHandler(platformView);
    }
    private async void LoadAsync(VideoContainer view, string name, CancellationToken cancellation)
    {
        try
        {
            var path = Path.Combine(FileSystem.CacheDirectory, name);
            if (!File.Exists(path))
            {
                var temporaryPath = Path.Combine(FileSystem.CacheDirectory, $"video-{Guid.NewGuid():N}.tmp");
                try
                {
                    await using (var source = await FileSystem.OpenAppPackageFileAsync(name))
                    await using (var target = File.Create(temporaryPath)) await source.CopyToAsync(target, cancellation);
                    cancellation.ThrowIfCancellationRequested();
                    File.Move(temporaryPath, path, true);
                }
                finally { if (File.Exists(temporaryPath)) File.Delete(temporaryPath); }
            }
            if (cancellation.IsCancellationRequested) return;
            var item = AVPlayerItem.FromUrl(NSUrl.FromFilename(path));
            _player = new AVQueuePlayer();
            _looper = AVPlayerLooper.FromPlayer(_player, item);
            view.PlayerLayer.Player = _player;
            _player.Play();
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Unable to load background video: {ex}"); }
    }
}

public sealed class VideoContainer : UIView
{
    public AVPlayerLayer PlayerLayer { get; } = new() { VideoGravity = AVLayerVideoGravity.ResizeAspectFill };
    public VideoContainer() { ClipsToBounds = true; Layer.AddSublayer(PlayerLayer); }
    public override void LayoutSubviews() { base.LayoutSubviews(); PlayerLayer.Frame = Bounds; }
}
